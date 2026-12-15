using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MYAcademy_IdentityEmailProject.Context;
using MYAcademy_IdentityEmailProject.Entities;
using MYAcademy_IdentityEmailProject.Services.Abstract;
using MYAcademy_IdentityEmailProject.Services.Shared;
using MYAcademy_IdentityEmailProject.ViewModels;

namespace MYAcademy_IdentityEmailProject.Services.Concrete;

public class TrashboxService : ITrashboxService
{
    private readonly EmailContext _context;
    private readonly UserManager<AppUser> _userManager;
    private readonly MessageCounterpartHelper _counterpartHelper;

    public TrashboxService(EmailContext context, UserManager<AppUser> userManager, MessageCounterpartHelper counterpartHelper)
    {
        _context = context;
        _userManager = userManager;
        _counterpartHelper = counterpartHelper;
    }
    public async Task<List<TrashItemViewModel>> GetTrashAsync(string currentUserEmail, string? searchTerm = null, int? categoryId = null)
    {
        var user = await _userManager.FindByEmailAsync(currentUserEmail);
        if (user is null) return new List<TrashItemViewModel>();

        var query = _context.MessageUserStates
            .Where(s => s.AppUserId == user.Id && s.IsDeleted)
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
            .OrderByDescending(s => s.Message.SendDate)
            .ToListAsync();

        var counterparts = await _counterpartHelper.ResolveAsync(rows, currentUserEmail);

        return rows.Select(s =>
        {
            var info = counterparts[s.MessageId];
            return new TrashItemViewModel
            {
                MessageId = s.Message.Id,
                CounterpartEmail = info.CounterpartEmail,
                CounterpartFullName = info.CounterpartFullName,
                Subject = s.Message.Subject,
                MessageDetail = s.Message.MessageDetail,
                SendDate = s.Message.SendDate,
                Categories = s.Message.MessageCategories
                .Select(mc => new MessageCategoryViewModel
                {
                    CategoryId = mc.CategoryId,
                    CategoryName = mc.Category.CategoryName,
                    ColorHex = mc.Category.ColorHex
                }).ToList()
            };
        }).ToList();
    }

    public async Task<MessageDetailViewModel?> GetTrashDetailAsync(Guid messageId, string currentUserEmail)
    {
        var user = await _userManager.FindByEmailAsync(currentUserEmail);
        if (user is null) return null;

        var state = await _context.MessageUserStates
            .FirstOrDefaultAsync(s => s.MessageId == messageId && s.AppUserId == user.Id && s.IsDeleted);

        if (state is null) return null;

        var message = await _context.Messages.FirstOrDefaultAsync(m => m.Id == messageId);
        if (message is null) return null;

        var isSender = message.SenderEmail == currentUserEmail;
        var counterpartEmail = isSender ? message.ReceiverEmail : message.SenderEmail;
        var counterpart = counterpartEmail != null
            ? await _context.Users.FirstOrDefaultAsync(u => u.Email == counterpartEmail)
            : null;
        var counterpartName = counterpart != null ? $"{counterpart.Name} {counterpart.Surname}" : counterpartEmail ?? string.Empty;

        return new MessageDetailViewModel
        {
            MessageId = message.Id,
            SenderFullName = isSender ? "Siz" : counterpartName,
            SenderEmail = message.SenderEmail,
            ReceiverFullName = isSender ? counterpartName : "Siz",
            ReceiverEmail = message.ReceiverEmail,
            Subject = message.Subject,
            MessageDetail = message.MessageDetail,
            SendDate = message.SendDate,
            Box = "Trashbox"
        };
    }

    public async Task<int> PermanentlyDeleteAsync(List<Guid> messageIds, string currentUserEmail)
    {
        if (messageIds is null || messageIds.Count == 0) return 0;

        var user = await _userManager.FindByEmailAsync(currentUserEmail);
        if (user is null) return 0;

        var states = await _context.MessageUserStates
            .Where(s => messageIds.Contains(s.MessageId) && s.AppUserId == user.Id && s.IsDeleted)
            .ToListAsync();

        _context.MessageUserStates.RemoveRange(states);

        await _context.SaveChangesAsync();
        return states.Count;
    }

    public async Task<int> RestoreAsync(List<Guid> messageIds, string currentUserEmail)
    {
        if (messageIds is null || messageIds.Count == 0) return 0;

        var user = await _userManager.FindByEmailAsync(currentUserEmail);
        if (user is null) return 0;

        var states = await _context.MessageUserStates
            .Where(s => messageIds.Contains(s.MessageId) && s.AppUserId == user.Id && s.IsDeleted)
            .ToListAsync();

        foreach (var s in states) s.IsDeleted = false;

        await _context.SaveChangesAsync();
        return states.Count;
    }
}
