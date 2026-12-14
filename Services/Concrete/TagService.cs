using Microsoft.EntityFrameworkCore;
using MYAcademy_IdentityEmailProject.Context;
using MYAcademy_IdentityEmailProject.Entities;
using MYAcademy_IdentityEmailProject.Services.Abstract;
using MYAcademy_IdentityEmailProject.Services.Shared;
using MYAcademy_IdentityEmailProject.ViewModels;

namespace MYAcademy_IdentityEmailProject.Services.Concrete;

public class TagService : ITagService
{
    private readonly EmailContext _context;
    private readonly MessageCounterpartHelper _counterpartHelper;

    public TagService(EmailContext context, MessageCounterpartHelper counterpartHepler)
    {
        _context = context;
        _counterpartHelper = counterpartHepler;
    }

    public async Task<List<Tag>> GetTagsForUserAsync(string userId)
    {
        return await _context.Tags
            .Where(t => t.AppUserId == userId)
            .OrderBy(t => t.TagName)
            .ToListAsync();
    }
    public async Task<Tag?> CreateTagAsync(string userId, string tagName, string? colorHex)
    {
        var alreadyExists = await _context.Tags
            .AnyAsync(t => t.AppUserId == userId && t.TagName == tagName);
        if (alreadyExists) return null;

        var tag = new Tag
        {
            AppUserId = userId,
            TagName = tagName,
            ColorHex = colorHex
        };

        _context.Tags.Add(tag);
        await _context.SaveChangesAsync();
        return tag;
    }
    public async Task<bool> DeleteTagAsync(string userId, int tagId)
    {
        var tag = await _context.Tags
            .FirstOrDefaultAsync(t => t.TagId == tagId && t.AppUserId == userId);
        if (tag is null) return false;

        _context.Tags.Remove(tag);
        await _context.SaveChangesAsync();
        return true;
    }
    public async Task<bool> AssignTagAsync(Guid messageId, int tagId, string userId)
    {
        var ownsTag = await _context.Tags.AnyAsync(t => t.TagId == tagId && t.AppUserId == userId);
        if (!ownsTag) return false;

        var canAccessMessage = await _context.MessageUserStates
            .AnyAsync(s => s.MessageId == messageId && s.AppUserId == userId && !s.IsDeleted);
        if (!canAccessMessage) return false;

        var alreadyAssigned = await _context.MessageTags
            .AnyAsync(mt => mt.MessageId == messageId && mt.TagId == tagId);
        if (alreadyAssigned) return false;

        _context.MessageTags.Add(new MessageTag { MessageId = messageId, TagId = tagId });
        await _context.SaveChangesAsync();
        return true;
    }
    public async Task<bool> RemoveTagAsync(Guid messageId, int tagId, string userId)
    {
        var ownsTag = await _context.Tags.AnyAsync(t => t.TagId == tagId && t.AppUserId == userId);
        if (!ownsTag) return false;

        var link = await _context.MessageTags
            .FirstOrDefaultAsync(mt => mt.MessageId == messageId && mt.TagId == tagId);
        if (link is null) return false;

        _context.MessageTags.Remove(link);
        await _context.SaveChangesAsync();
        return true;
    }
    public async Task<List<Tag>> GetTagsForMessageAsync(Guid messageId, string userId)
    {
        return await _context.MessageTags
            .Where(mt => mt.MessageId == messageId && mt.Tag.AppUserId == userId)
            .Select(mt => mt.Tag)
            .ToListAsync();
    }

    public async Task<Tag?> GetTagByIdAsync(int tagId, string userId)
    {
        return await _context.Tags
            .FirstOrDefaultAsync(t => t.TagId == tagId && t.AppUserId == userId);
    }

    public async Task<List<InboxMessageViewModel>> GetTagMessagesAsync(int tagId, string userId, string userEmail, string? searchTerm = null)
    {
        var ownsTag = await _context.Tags.AnyAsync(t => t.TagId == tagId && t.AppUserId == userId);
        if (!ownsTag) return new List<InboxMessageViewModel>();

        var statesQuery = _context.MessageUserStates
            .Include(s => s.Message).ThenInclude(m => m.MessageCategories).ThenInclude(mc => mc.Category)
            .Include(s => s.Message).ThenInclude(m => m.MessageTags).ThenInclude(mt => mt.Tag)
            .Where(s => s.AppUserId == userId && !s.IsDeleted
            && s.Message.MessageTags.Any(mt => mt.TagId == tagId));

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            statesQuery = statesQuery.Where(s =>
                s.Message.Subject.Contains(term) ||
                s.Message.MessageDetail.Contains(term));
        }

        var states = await statesQuery
            .OrderByDescending(s => s.Message.SendDate)
            .ToListAsync();

        var counterparts = await _counterpartHelper.ResolveAsync(states, userEmail);

        return states.Select(s =>
            {
                var info = counterparts[s.MessageId];
                return new InboxMessageViewModel
                {
                    MessageId = s.Message.Id,
                    SenderFullName = info.CounterpartFullName,
                    SenderEmail = info.CounterpartEmail,
                    IsSender = info.IsSender,
                    Subject = s.Message.Subject,
                    MessageDetail = s.Message.MessageDetail,
                    SendDate = s.Message.SendDate,
                    IsRead = s.IsRead,
                    IsStarred = s.IsStarred,
                    Categories = s.Message.MessageCategories.Select(mc => new MessageCategoryViewModel
                    {
                        CategoryId = mc.CategoryId,
                        CategoryName = mc.Category.CategoryName,
                        ColorHex = mc.Category.ColorHex
                    }).ToList(),
                    Tags = s.Message.MessageTags
                    .Where(mt => mt.Tag.AppUserId == userId)
                    .Select(mt => new MessageTagViewModel
                    {
                        TagId = mt.TagId,
                        TagName = mt.Tag.TagName,
                        ColorHex = mt.Tag.ColorHex
                    }).ToList()
                };
            }).ToList();
    }
}
