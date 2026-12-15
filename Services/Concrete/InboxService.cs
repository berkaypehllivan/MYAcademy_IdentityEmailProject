using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MYAcademy_IdentityEmailProject.Context;
using MYAcademy_IdentityEmailProject.Entities;
using MYAcademy_IdentityEmailProject.Entities.Enums;
using MYAcademy_IdentityEmailProject.Services.Abstract;
using MYAcademy_IdentityEmailProject.Services.Shared;
using MYAcademy_IdentityEmailProject.ViewModels;

namespace MYAcademy_IdentityEmailProject.Services.Concrete;

public class InboxService : IInboxService
{
    private readonly EmailContext _context;
    private readonly UserManager<AppUser> _userManager;
    private readonly MessageStateHelper _stateHelper;

    public InboxService(MessageStateHelper stateHelper, UserManager<AppUser> userManager, EmailContext context)
    {
        _stateHelper = stateHelper;
        _userManager = userManager;
        _context = context;
    }

    public async Task<List<InboxMessageViewModel>> GetInboxAsync(string receiverEmail, string? searchTerm = null, int? categoryId = null)
    {
        var currentUser = await _userManager.FindByEmailAsync(receiverEmail);
        if (currentUser == null)
            return new List<InboxMessageViewModel>();

        var messagesQuery = _context.Messages.FilterByCategory(categoryId);

        var query =
            from s in _context.MessageUserStates
            join m in messagesQuery on s.MessageId equals m.Id
            join u in _context.Users on m.SenderEmail equals u.Email into senderJoin
            from sender in senderJoin.DefaultIfEmpty()
            where s.AppUserId == currentUser.Id && !s.IsDeleted
            && m.Status == MessageStatus.Sent && m.ReceiverEmail == receiverEmail
            select new { Message = m, Sender = sender, State = s };

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(x =>
                x.Message.Subject.Contains(term) ||
                x.Message.MessageDetail.Contains(term) ||
                x.Message.SenderEmail.Contains(term) ||
                (x.Sender != null && (x.Sender.Name.Contains(term) || x.Sender.Surname.Contains(term))));

        }

        return await query
            .OrderByDescending(x => x.Message.SendDate)
            .Select(x => new InboxMessageViewModel
            {
                MessageId = x.Message.Id,
                SenderFullName = x.Sender != null ? x.Sender.Name + " " + x.Sender.Surname : x.Message.SenderEmail,
                SenderEmail = x.Message.SenderEmail,
                Subject = x.Message.Subject,
                MessageDetail = x.Message.MessageDetail,
                SendDate = x.Message.SendDate,
                IsRead = x.State.IsRead,
                IsStarred = x.State.IsStarred,
                Categories = x.Message.MessageCategories
                .Select(mc => new MessageCategoryViewModel
                {
                    CategoryId = mc.CategoryId,
                    CategoryName = mc.Category.CategoryName,
                    ColorHex = mc.Category.ColorHex
                }).ToList(),
                Tags = x.Message.MessageTags
                .Where(mt => mt.Tag.AppUserId == currentUser.Id)
                .Select(mt => new MessageTagViewModel
                {
                    TagId = mt.TagId,
                    TagName = mt.Tag.TagName,
                    ColorHex = mt.Tag.ColorHex
                })
                .ToList()
            })
            .ToListAsync();
    }

    public async Task<MessageDetailViewModel?> GetMessageDetailAsync(Guid messageId, string currentUserEmail)
    {
        var currentUser = await _userManager.FindByEmailAsync(currentUserEmail);
        if (currentUser == null)
            return null;

        var state = await _context.MessageUserStates
            .FirstOrDefaultAsync(s => s.MessageId == messageId && s.AppUserId == currentUser.Id && !s.IsDeleted);
        if (state == null) return null;

        var message = await _context.Messages
            .FirstOrDefaultAsync(m => m.Id == messageId);

        if (message is null || message.ReceiverEmail != currentUserEmail)
            return null;

        var sender = await _context.Users.FirstOrDefaultAsync(u => u.Email == message.SenderEmail);
        var senderFullName = sender != null ? $"{sender.Name} {sender.Surname}" : message.SenderEmail;

        return new MessageDetailViewModel
        {
            MessageId = message.Id,
            SenderFullName = senderFullName,
            SenderEmail = message.SenderEmail,
            Subject = message.Subject,
            MessageDetail = message.MessageDetail,
            SendDate = message.SendDate,
            IsRead = state.IsRead,
            Box = "Inbox"
        };
    }

    public async Task MarkAsReadAsync(Guid messageId, string currentUserEmail)
    {
        var user = await _userManager.FindByEmailAsync(currentUserEmail);
        if (user is null) return;

        var state = await _context.MessageUserStates
            .FirstOrDefaultAsync(s => s.MessageId == messageId && s.AppUserId == user.Id);

        if (state is null) return;

        state.IsRead = true;
        await _context.SaveChangesAsync();
    }

    public async Task MarkAsUnreadAsync(Guid messageId, string currentUserEmail)
    {
        var user = await _userManager.FindByEmailAsync(currentUserEmail);
        if (user is null) return;

        var state = await _context.MessageUserStates
            .FirstOrDefaultAsync(s => s.MessageId == messageId && s.AppUserId == user.Id);

        if (state is null) return;

        state.IsRead = false;
        await _context.SaveChangesAsync();
    }

    public async Task<int> DeleteInboxMessagesAsync(List<Guid> messageIds, string receiverEmail)
    {
        var user = await _userManager.FindByEmailAsync(receiverEmail);
        if (user is null) return 0;

        return await _stateHelper.SoftDeleteForUserAsync(messageIds, user.Id);
    }

    public async Task<NavbarNotificationViewModel> GetNavbarNotificationsAsync(string receiverEmail, int take = 5)
    {
        var currentUser = await _userManager.FindByEmailAsync(receiverEmail);
        if (currentUser is null)
            return new NavbarNotificationViewModel();

        var query =
            from s in _context.MessageUserStates
            join m in _context.Messages on s.MessageId equals m.Id
            join u in _context.Users on m.SenderEmail equals u.Email into senderJoin
            from sender in senderJoin.DefaultIfEmpty()
            where s.AppUserId == currentUser.Id && !s.IsDeleted && !s.IsRead
            && m.Status == MessageStatus.Sent && m.ReceiverEmail == receiverEmail
            select new { Message = m, Sender = sender };

        var unreadCount = await query.CountAsync();

        var recent = await query
            .OrderByDescending(x => x.Message.SendDate)
            .Take(take)
.Select(x => new NavbarNotificationItemViewModel
{
    MessageId = x.Message.Id,
    SenderFullName = x.Sender != null
        ? (x.Sender.Name + " " + x.Sender.Surname).Trim()
        : x.Message.SenderEmail,
    Subject = string.IsNullOrWhiteSpace(x.Message.Subject) ? "(Konu yok)" : x.Message.Subject,
    SendDate = x.Message.SendDate
})
            .ToListAsync();

        return new NavbarNotificationViewModel
        {
            UnreadCount = unreadCount,
            Items = recent
        };
    }
}
