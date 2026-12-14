using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MYAcademy_IdentityEmailProject.Context;
using MYAcademy_IdentityEmailProject.Entities;
using MYAcademy_IdentityEmailProject.Services.Abstract;
using MYAcademy_IdentityEmailProject.Services.Shared;
using MYAcademy_IdentityEmailProject.ViewModels;

namespace MYAcademy_IdentityEmailProject.Services.Concrete;

public class StarredboxService : IStarredboxService
{
    private readonly EmailContext _context;
    private readonly UserManager<AppUser> _userManager;
    private readonly MessageCounterpartHelper _counterpartHelper;

    public StarredboxService(EmailContext context, UserManager<AppUser> userManager, MessageCounterpartHelper counterpartHelper)
    {
        _context = context;
        _userManager = userManager;
        _counterpartHelper = counterpartHelper;
    }

    public async Task<List<StarredMessageViewModel>> GetStarredAsync(string currentUserEmail, string? searchTerm = null, int? categoryId = null)
    {
        var user = await _userManager.FindByEmailAsync(currentUserEmail);
        if (user is null) return new List<StarredMessageViewModel>();

        var query = _context.MessageUserStates
            .Where(s => s.AppUserId == user.Id && s.IsStarred && !s.IsDeleted)
            .FilterByCategory(categoryId);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(s => s.Message.Subject.Contains(term) || s.Message.MessageDetail.Contains(term));
        }

        var rows = await query
            .Include(s => s.Message)
                .ThenInclude(m => m.MessageCategories)
                    .ThenInclude(mc => mc.Category)
            .Include(s => s.Message)
                .ThenInclude(m => m.MessageTags)
                    .ThenInclude(mt => mt.Tag)
            .OrderByDescending(s => s.Message.SendDate)
            .ToListAsync();

        var counterparts = await _counterpartHelper.ResolveAsync(rows, currentUserEmail);

        return rows.Select(s =>
        {
            var info = counterparts[s.MessageId];
            return new StarredMessageViewModel
            {
                MessageId = s.Message.Id,
                Box = info.IsSender ? "Sendbox" : "Inbox",
                CounterpartEmail = info.CounterpartEmail,
                CounterpartFullName = info.CounterpartFullName,
                Subject = s.Message.Subject,
                MessageDetail = s.Message.MessageDetail,
                SendDate = s.Message.SendDate,
                IsRead = s.IsRead,
                Categories = s.Message.MessageCategories
            .Select(mc => new MessageCategoryViewModel
            {
                CategoryId = mc.CategoryId,
                CategoryName = mc.Category.CategoryName,
                ColorHex = mc.Category.ColorHex
            })
            .ToList(),
                Tags = s.Message.MessageTags
                    .Where(mt => mt.Tag.AppUserId == user.Id)
                    .Select(mt => new MessageTagViewModel
                    {
                        TagId = mt.TagId,
                        TagName = mt.Tag.TagName,
                        ColorHex = mt.Tag.ColorHex
                    })
            .ToList()
            };
        }).ToList();
    }

    public async Task<int> UnstarMessagesAsync(List<Guid> messageIds, string currentUserEmail)
    {
        if (messageIds is null || messageIds.Count == 0)
            return 0;

        var user = await _userManager.FindByEmailAsync(currentUserEmail);
        if (user is null) return 0;

        var states = await _context.MessageUserStates
            .Where(s => messageIds.Contains(s.MessageId) && s.AppUserId == user.Id && s.IsStarred)
            .ToListAsync();

        foreach (var s in states) s.IsStarred = false;

        await _context.SaveChangesAsync();
        return states.Count;
    }
}
