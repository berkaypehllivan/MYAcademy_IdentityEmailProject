using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MYAcademy_IdentityEmailProject.Context;
using MYAcademy_IdentityEmailProject.Entities;
using MYAcademy_IdentityEmailProject.Entities.Enums;
using MYAcademy_IdentityEmailProject.Services.Abstract;
using MYAcademy_IdentityEmailProject.Services.Shared;
using MYAcademy_IdentityEmailProject.ViewModels;

namespace MYAcademy_IdentityEmailProject.Services.Concrete;

public class SendboxService : ISendboxService
{
    private readonly EmailContext _context;
    private readonly UserManager<AppUser> _userManager;
    private readonly MessageStateHelper _stateHelper;

    public SendboxService(EmailContext context, UserManager<AppUser> userManager, MessageStateHelper stateHelper)
    {
        _context = context;
        _userManager = userManager;
        _stateHelper = stateHelper;
    }

    public async Task<List<SentMessageViewModel>> GetSentMessagesAsync(string senderEmail, string? searchTerm = null, int? categoryId = null)
    {
        var currentUser = await _userManager.FindByEmailAsync(senderEmail);
        if (currentUser == null) return new List<SentMessageViewModel>();

        var messagesQuery = _context.Messages.FilterByCategory(categoryId);

        var query =
           from s in _context.MessageUserStates
           join m in messagesQuery on s.MessageId equals m.Id
           join u in _context.Users on m.ReceiverEmail equals u.Email into receiverJoin
           from receiver in receiverJoin.DefaultIfEmpty()
           where s.AppUserId == currentUser.Id && !s.IsDeleted
                 && m.Status == MessageStatus.Sent && m.SenderEmail == senderEmail
           select new { Message = m, Receiver = receiver, State = s };

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(x =>
                x.Message.Subject.Contains(term) ||
                x.Message.MessageDetail.Contains(term) ||
                x.Message.ReceiverEmail!.Contains(term) ||
                (x.Receiver != null && (x.Receiver.Name.Contains(term) || x.Receiver.Surname.Contains(term))));
        }

        return await query
            .OrderByDescending(x => x.Message.SendDate)
            .Select(x => new SentMessageViewModel
            {
                MessageId = x.Message.Id,
                ReceiverFullName = x.Receiver != null ? x.Receiver.Name + " " + x.Receiver.Surname : x.Message.ReceiverEmail!,
                ReceiverEmail = x.Message.ReceiverEmail!,
                Subject = x.Message.Subject,
                MessageDetail = x.Message.MessageDetail,
                SendDate = x.Message.SendDate,
                IsStarred = x.State.IsStarred,
                Categories = x.Message.MessageCategories
            .Select(mc => new MessageCategoryViewModel
            {
                CategoryId = mc.CategoryId,
                CategoryName = mc.Category.CategoryName,
                ColorHex = mc.Category.ColorHex
            })
            .ToList(),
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

    public async Task<MessageDetailViewModel?> GetSentMessageDetailAsync(Guid messageId, string currentUserEmail)
    {
        var currentUser = await _userManager.FindByEmailAsync(currentUserEmail);
        if (currentUser is null)
            return null;

        var state = await _context.MessageUserStates
            .FirstOrDefaultAsync(s => s.MessageId == messageId && s.AppUserId == currentUser.Id && !s.IsDeleted);
        if (state is null)
            return null;

        var message = await _context.Messages
                .FirstOrDefaultAsync(m => m.Id == messageId);

        if (message is null || message.SenderEmail != currentUserEmail)
            return null;

        var receiver = await _context.Users.FirstOrDefaultAsync(u => u.Email == message.ReceiverEmail);

        return new MessageDetailViewModel
        {
            MessageId = message.Id,
            SenderFullName = "Siz",
            SenderEmail = message.SenderEmail,
            ReceiverFullName = receiver != null ? $"{receiver.Name} {receiver.Surname}" : message.ReceiverEmail,
            ReceiverEmail = message.ReceiverEmail!,
            Subject = message.Subject,
            MessageDetail = message.MessageDetail,
            SendDate = message.SendDate,
            Box = "Sendbox"
        };
    }

    public async Task<int> DeleteSentMessagesAsync(List<Guid> messageIds, string senderEmail)
    {
        var user = await _userManager.FindByEmailAsync(senderEmail);
        if (user is null) return 0;

        return await _stateHelper.SoftDeleteForUserAsync(messageIds, user.Id);
    }
}
