using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MYAcademy_IdentityEmailProject.Context;
using MYAcademy_IdentityEmailProject.Entities;
using MYAcademy_IdentityEmailProject.Entities.Enums;
using MYAcademy_IdentityEmailProject.ViewModels;

namespace MYAcademy_IdentityEmailProject.Services;

public class MessageService : IMessageService
{
    private readonly EmailContext _context;
    private readonly UserManager<AppUser> _userManager;

    public MessageService(EmailContext context, UserManager<AppUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<List<InboxMessageViewModel>> GetInboxAsync(string receiverEmail, string? searchTerm = null, int? categoryId = null)
    {
        var currentUser = await _userManager.FindByEmailAsync(receiverEmail);
        if (currentUser is null)
            return new List<InboxMessageViewModel>();

        var query =
            from s in _context.MessageUserStates
            join m in _context.Messages on s.MessageId equals m.Id
            join u in _context.Users on m.SenderEmail equals u.Email into senderJoin
            from sender in senderJoin.DefaultIfEmpty()
            where s.AppUserId == currentUser.Id && !s.IsDeleted
            && m.Status == MessageStatus.Sent && m.ReceiverEmail == receiverEmail
            select new { Message = m, Sender = sender, State = s };

        if (categoryId.HasValue)
            query = query.Where(x => x.Message.CategoryId == categoryId.Value);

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
                CategoryName = x.Message.Category != null ? x.Message.Category.CategoryName : null
            })
            .ToListAsync();
    }

    public async Task<MessageDetailViewModel?> GetMessageDetailAsync(Guid messageId, string currentUserEmail)
    {
        var currentUser = await _userManager.FindByEmailAsync(currentUserEmail);
        if (currentUser is null)
            return null;

        var state = await _context.MessageUserStates
            .FirstOrDefaultAsync(s => s.MessageId == messageId && s.AppUserId == currentUser.Id && !s.IsDeleted);
        if (state is null) return null;

        var message = await _context.Messages
            .Include(m => m.Category)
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
            CategoryName = message.Category?.CategoryName,
            Box = "Inbox"
        };
    }

    public async Task<List<SentMessageViewModel>> GetSentMessagesAsync(string senderEmail, string? searchTerm = null)
    {
        var currentUser = await _userManager.FindByEmailAsync(senderEmail);
        if (currentUser is null)
            return new List<SentMessageViewModel>();

        var query =
            from s in _context.MessageUserStates
            join m in _context.Messages on s.MessageId equals m.Id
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
                x.Message.ReceiverEmail.Contains(term) ||
                (x.Receiver != null && (x.Receiver.Name.Contains(term) || x.Receiver.Surname.Contains(term))));
        }

        return await query
            .OrderByDescending(x => x.Message.SendDate)
            .Select(x => new SentMessageViewModel
            {
                MessageId = x.Message.Id,
                ReceiverFullName = x.Receiver != null ? x.Receiver.Name + " " + x.Receiver.Surname : x.Message.ReceiverEmail,
                ReceiverEmail = x.Message.ReceiverEmail,
                Subject = x.Message.Subject,
                MessageDetail = x.Message.MessageDetail,
                SendDate = x.Message.SendDate,
                IsStarred = x.State.IsStarred,
                CategoryName = x.Message.Category != null ? x.Message.Category.CategoryName : null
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
                .Include(m => m.Category)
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
            CategoryName = message.Category?.CategoryName,
            Box = "Sendbox"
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

    public async Task ReplyAsync(Guid originalMessageId, string currentUserEmail, string body)
    {
        var original = await _context.Messages.FindAsync(originalMessageId);
        if (original is null) return;

        var sender = await _userManager.FindByEmailAsync(currentUserEmail);
        var receiver = await _userManager.FindByEmailAsync(original.SenderEmail);

        if (sender is null || receiver is null) return;

        var reply = new Message
        {
            Id = Guid.CreateVersion7(),
            SenderEmail = currentUserEmail,
            ReceiverEmail = original.SenderEmail,
            Subject = original.Subject.StartsWith("Re:") ? original.Subject : $"Re: {original.Subject}",
            MessageDetail = body,
            SendDate = DateTime.Now,
            Status = MessageStatus.Sent,
            CategoryId = original.CategoryId,
        };

        _context.Messages.Add(reply);

        _context.MessageUserStates.AddRange(
            new MessageUserState { MessageId = reply.Id, AppUserId = sender.Id, IsRead = true },
            new MessageUserState { MessageId = reply.Id, AppUserId = receiver.Id, IsRead = false }
            );

        await _context.SaveChangesAsync();
    }

    public async Task ForwardAsync(Guid originalMessageId, string currentUserEmail, string toEmail, string? note)
    {
        var original = await _context.Messages.FindAsync(originalMessageId);
        if (original is null) return;

        var sender = await _userManager.FindByEmailAsync(currentUserEmail);
        var receiver = await _userManager.FindByEmailAsync(toEmail);

        if (sender is null || receiver is null) return;

        var forwardBody = string.IsNullOrWhiteSpace(note)
            ? original.MessageDetail
            : $"{note}\n\n---------- İletilen mesaj ----------\n{original.MessageDetail}";

        var forwarded = new Message
        {
            Id = Guid.CreateVersion7(),
            SenderEmail = currentUserEmail,
            ReceiverEmail = toEmail,
            Subject = original.Subject.StartsWith("Fwd:") ? original.Subject : $"Fwd: {original.Subject}",
            MessageDetail = forwardBody,
            SendDate = DateTime.Now,
            Status = MessageStatus.Sent,
            CategoryId = original.CategoryId
        };

        _context.Messages.Add(forwarded);

        _context.MessageUserStates.AddRange(
       new MessageUserState { MessageId = forwarded.Id, AppUserId = sender.Id, IsRead = true },
       new MessageUserState { MessageId = forwarded.Id, AppUserId = receiver.Id, IsRead = false }
   );

        await _context.SaveChangesAsync();
    }

    public async Task<bool> SendMessageAsync(string senderEmail, string receiverEmail, string subject, string body)
    {
        var sender = await _userManager.FindByEmailAsync(senderEmail);
        var receiver = await _userManager.FindByEmailAsync(receiverEmail);

        if (sender is null || receiver is null)
            return false;

        var message = new Message
        {
            Id = Guid.CreateVersion7(),
            SenderEmail = senderEmail,
            ReceiverEmail = receiverEmail,
            Subject = subject,
            MessageDetail = body,
            SendDate = DateTime.Now,
            Status = MessageStatus.Sent,
            CategoryId = 1
        };

        _context.Messages.Add(message);

        _context.MessageUserStates.AddRange(
            new MessageUserState { MessageId = message.Id, AppUserId = sender.Id, IsRead = true },
            new MessageUserState { MessageId = message.Id, AppUserId = receiver.Id, IsRead = false }
            );

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<Guid> SaveDraftAsync(Guid? draftId, string senderEmail, string? receiverEmail, string? subject, string? body)
    {
        Message draft;

        if (draftId.HasValue)
        {
            draft = await _context.Messages
                .FirstOrDefaultAsync(m => m.Id == draftId.Value && m.SenderEmail == senderEmail && m.Status == MessageStatus.Draft);

            if (draft is null)
                throw new InvalidOperationException("Taslak bulunamadı.");
        }
        else
        {
            draft = new Message
            {
                Id = Guid.CreateVersion7(),
                SenderEmail = senderEmail,
                Status = MessageStatus.Draft,
                CategoryId = 1
            };
            _context.Messages.Add(draft);
        }

        draft.ReceiverEmail = receiverEmail;
        draft.Subject = subject ?? string.Empty;
        draft.MessageDetail = body ?? string.Empty;
        draft.SendDate = DateTime.Now;

        await _context.SaveChangesAsync();

        return draft.Id;
    }

    public async Task<List<DraftMessageViewModel>> GetDraftsAsync(string senderEmail, string? searchTerm = null)
    {
        var query = _context.Messages.Where(m => m.SenderEmail == senderEmail && m.Status == MessageStatus.Draft);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(m =>
                m.Subject.Contains(term) ||
                m.MessageDetail.Contains(term) ||
                (m.ReceiverEmail != null && m.ReceiverEmail.Contains(term)));
        }

        return await query
            .OrderByDescending(m => m.SendDate)
            .Select(m => new DraftMessageViewModel
            {
                DraftId = m.Id,
                ReceiverEmail = m.ReceiverEmail,
                Subject = m.Subject,
                MessageDetail = m.MessageDetail,
                LastUpdated = m.SendDate
            })
            .ToListAsync();
    }

    public async Task<CreateMessageViewModel?> GetDraftDetailAsync(Guid draftId, string senderEmail)
    {
        var draft = await _context.Messages
            .FirstOrDefaultAsync(m => m.Id == draftId && m.SenderEmail == senderEmail && m.Status == MessageStatus.Draft);

        if (draft is null)
            return null;

        return new CreateMessageViewModel
        {
            DraftId = draft.Id,
            ReceiverEmail = draft.ReceiverEmail ?? string.Empty,
            Subject = draft.Subject,
            MessageDetail = draft.MessageDetail,
        };
    }

    public async Task<bool> SendDraftAsync(Guid draftId, string senderEmail, string receiverEmail, string subject, string body)
    {
        var sender = await _userManager.FindByEmailAsync(senderEmail);
        var receiver = await _userManager.FindByEmailAsync(receiverEmail);

        if (sender is null || receiver is null)
            return false;

        var draft = await _context.Messages
            .FirstOrDefaultAsync(m => m.Id == draftId && m.SenderEmail == senderEmail && m.Status == MessageStatus.Draft);

        if (draft is null)
            return false;

        draft.ReceiverEmail = receiverEmail;
        draft.Subject = subject;
        draft.MessageDetail = body;
        draft.SendDate = DateTime.Now;
        draft.Status = MessageStatus.Sent;

        _context.MessageUserStates.AddRange(
            new MessageUserState { MessageId = draft.Id, AppUserId = sender.Id, IsRead = true },
            new MessageUserState { MessageId = draft.Id, AppUserId = receiver.Id, IsRead = false }
        );

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<int> DeleteDraftsAsync(List<Guid> draftIds, string currentUserEmail)
    {
        if (draftIds is null || draftIds.Count == 0)
            return 0;

        var drafts = await _context.Messages
        .Where(m => draftIds.Contains(m.Id) && m.Status == MessageStatus.Draft && m.SenderEmail == currentUserEmail)
        .ToListAsync();

        _context.Messages.RemoveRange(drafts);

        await _context.SaveChangesAsync();
        return drafts.Count;
    }

    public Task<int> DeleteInboxMessagesAsync(List<Guid> messageIds, string receiverEmail) =>
        SoftDeleteForUserAsync(messageIds, receiverEmail);

    public Task<int> DeleteSentMessagesAsync(List<Guid> messageIds, string senderEmail) =>
        SoftDeleteForUserAsync(messageIds, senderEmail);

    public async Task<List<TrashItemViewModel>> GetTrashAsync(string currentUserEmail, string? searchTerm = null)
    {
        var user = await _userManager.FindByEmailAsync(currentUserEmail);
        if (user is null) return new List<TrashItemViewModel>();

        var query = _context.MessageUserStates
            .Include(s => s.Message).ThenInclude(m => m.Category)
            .Where(s => s.AppUserId == user.Id && s.IsDeleted);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(s => s.Message.Subject.Contains(term) || s.Message.MessageDetail.Contains(term));
        }

        var rows = await query.OrderByDescending(s => s.Message.SendDate).ToListAsync();

        var counterpartEmails = rows
            .Select(s => s.Message.SenderEmail == currentUserEmail ? s.Message.ReceiverEmail : s.Message.SenderEmail)
            .Where(e => e != null).Distinct().ToList();

        var users = await _context.Users
            .Where(u => counterpartEmails.Contains(u.Email))
            .ToDictionaryAsync(u => u.Email, u => $"{u.Name} {u.Surname}");

        return rows.Select(s =>
        {
            var isSender = s.Message.SenderEmail == currentUserEmail;
            var counterpartEmail = isSender ? s.Message.ReceiverEmail : s.Message.SenderEmail;
            var counterpartName = counterpartEmail != null && users.TryGetValue(counterpartEmail, out var name)
                ? name : counterpartEmail ?? string.Empty;

            return new TrashItemViewModel
            {
                MessageId = s.Message.Id,
                Category = s.Message.Category?.CategoryName ?? string.Empty,
                CounterpartEmail = counterpartEmail ?? string.Empty,
                CounterpartFullName = counterpartName,
                Subject = s.Message.Subject,
                MessageDetail = s.Message.MessageDetail,
                SendDate = s.Message.SendDate
            };
        }).ToList();
    }

    public async Task<MessageDetailViewModel> GetTrashDetailAsync(Guid messageId, string currentUserEmail)
    {
        var user = await _userManager.FindByEmailAsync(currentUserEmail);
        if (user is null) return null;

        var state = await _context.MessageUserStates
            .FirstOrDefaultAsync(s => s.MessageId == messageId && s.AppUserId == user.Id && s.IsDeleted);

        if (state is null) return null;

        var message = await _context.Messages.Include(m => m.Category).FirstOrDefaultAsync(m => m.Id == messageId);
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
            CategoryName = message.Category?.CategoryName,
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
        if (states.Count == 0) return 0;

        var affectedMessageIds = states.Select(s => s.MessageId).Distinct().ToList();

        _context.MessageUserStates.RemoveRange(states);
        await _context.SaveChangesAsync();

        var orphanMessages = await _context.Messages
            .Where(m => affectedMessageIds.Contains(m.Id) && !_context.MessageUserStates.Any(s => s.MessageId == m.Id))
            .ToListAsync();

        if (orphanMessages.Count > 0)
        {
            _context.Messages.RemoveRange(orphanMessages);
            await _context.SaveChangesAsync();
        }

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

    public async Task<List<StarredMessageViewModel>> GetStarredAsync(string currentUserEmail, string? searchTerm = null)
    {
        var user = await _userManager.FindByEmailAsync(currentUserEmail);
        if (user is null) return new List<StarredMessageViewModel>();

        var query = _context.MessageUserStates
            .Include(s => s.Message).ThenInclude(m => m.Category)
            .Where(s => s.AppUserId == user.Id && s.IsStarred && !s.IsDeleted);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(s => s.Message.Subject.Contains(term) || s.Message.MessageDetail.Contains(term));
        }
        var rows = await query.OrderByDescending(s => s.Message.SendDate).ToListAsync();

        var counterpartEmails = rows
            .Select(s => s.Message.SenderEmail == currentUserEmail ? s.Message.ReceiverEmail : s.Message.SenderEmail)
            .Where(e => e != null).Distinct().ToList();

        var users = await _context.Users
            .Where(u => counterpartEmails.Contains(u.Email))
            .ToDictionaryAsync(u => u.Email, u => $"{u.Name} {u.Surname}");

        return rows.Select(s =>
        {
            var isSender = s.Message.SenderEmail == currentUserEmail;
            var counterpartEmail = isSender ? s.Message.ReceiverEmail : s.Message.SenderEmail;
            var counterpartName = counterpartEmail != null && users.TryGetValue(counterpartEmail, out var name)
                ? name : counterpartEmail ?? string.Empty;

            return new StarredMessageViewModel
            {
                MessageId = s.Message.Id,
                Box = isSender ? "Sendbox" : "Inbox",
                CounterpartEmail = counterpartEmail ?? string.Empty,
                CounterpartFullName = counterpartName,
                Subject = s.Message.Subject,
                MessageDetail = s.Message.MessageDetail,
                SendDate = s.Message.SendDate,
                IsRead = s.IsRead,
                CategoryName = s.Message.Category?.CategoryName
            };
        }).ToList();
    }

    public async Task<int> UnstarMessagesAsync(List<Guid> messageIds, string currentUserEmail)
    {
        if (messageIds is null || messageIds.Count == 0) return 0;

        var user = await _userManager.FindByEmailAsync(currentUserEmail);
        if (user is null) return 0;

        var states = await _context.MessageUserStates
            .Where(s => messageIds.Contains(s.MessageId) && s.AppUserId == user.Id && s.IsStarred)
            .ToListAsync();

        foreach (var s in states) s.IsStarred = false;

        await _context.SaveChangesAsync();
        return states.Count;
    }

    public async Task<bool> ToggleStarAsync(Guid messageId, string currentUserEmail)
    {
        var user = await _userManager.FindByEmailAsync(currentUserEmail);
        if (user is null) return false;

        var state = await _context.MessageUserStates
            .FirstOrDefaultAsync(s => s.MessageId == messageId && s.AppUserId == user.Id);

        if (state is null) return false;

        state.IsStarred = !state.IsStarred;
        await _context.SaveChangesAsync();
        return state.IsStarred;
    }


    private async Task<int> SoftDeleteForUserAsync(List<Guid> messageIds, string userEmail)
    {
        if (messageIds is null || messageIds.Count == 0) return 0;

        var user = await _userManager.FindByEmailAsync(userEmail);
        if (user is null) return 0;

        var states = await _context.MessageUserStates
        .Where(s => messageIds.Contains(s.MessageId) && s.AppUserId == user.Id && !s.IsDeleted)
        .ToListAsync();

        foreach (var s in states) s.IsDeleted = true;

        await _context.SaveChangesAsync();
        return states.Count;

    }

    public async Task<bool> CanAccessMessageAsync(Guid messageId, string currentUserEmail)
    {
        var user = await _userManager.FindByEmailAsync(currentUserEmail);
        if (user is null) return false;

        return await _context.MessageUserStates
            .AnyAsync(s => s.MessageId == messageId && s.AppUserId == user.Id && !s.IsDeleted);
    }
}
