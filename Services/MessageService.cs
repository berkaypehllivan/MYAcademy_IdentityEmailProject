using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MYAcademy_IdentityEmailProject.Context;
using MYAcademy_IdentityEmailProject.Entities;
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
        var query =
                from m in _context.Messages
                join u in _context.Users on m.SenderEmail equals u.Email into senderJoin
                from sender in senderJoin.DefaultIfEmpty()
                where m.ReceiverEmail == receiverEmail && !m.IsDraft && !m.DeletedByReceiver
                select new { Message = m, Sender = sender };

        if (categoryId.HasValue)
        {
            query = query.Where(x => x.Message.CategoryId == categoryId.Value);
        }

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
                MessageId = x.Message.MessageId,
                SenderFullName = x.Sender != null ? x.Sender.Name + " " + x.Sender.Surname : x.Message.SenderEmail,
                SenderEmail = x.Message.SenderEmail,
                Subject = x.Message.Subject,
                MessageDetail = x.Message.MessageDetail,
                SendDate = x.Message.SendDate,
                IsRead = x.Message.IsRead,
                IsStarred = x.Message.IsStarred,
                CategoryName = x.Message.Category != null ? x.Message.Category.CategoryName : null
            })
            .ToListAsync();
    }

    public async Task<MessageDetailViewModel?> GetMessageDetailAsync(int messageId, string currentUserEmail)
    {
        var message = await _context.Messages
            .Include(m => m.Category)
            .FirstOrDefaultAsync(m => m.MessageId == messageId);

        if (message is null || message.ReceiverEmail != currentUserEmail || message.DeletedByReceiver)
            return null;

        var sender = await _context.Users.FirstOrDefaultAsync(u => u.Email == message.SenderEmail);
        var senderFullName = sender != null ? $"{sender.Name} {sender.Surname}" : message.SenderEmail;

        return new MessageDetailViewModel
        {
            MessageId = message.MessageId,
            SenderFullName = senderFullName,
            SenderEmail = message.SenderEmail,
            Subject = message.Subject,
            MessageDetail = message.MessageDetail,
            SendDate = message.SendDate,
            IsRead = message.IsRead,
            CategoryName = message.Category?.CategoryName,
            Box = "Inbox"
        };
    }

    public async Task<List<SentMessageViewModel>> GetSentMessagesAsync(string senderEmail, string? searchTerm = null)
    {
        var query =
            from m in _context.Messages
            join u in _context.Users on m.ReceiverEmail equals u.Email into receiverJoin
            from receiver in receiverJoin.DefaultIfEmpty()
            where m.SenderEmail == senderEmail && !m.IsDraft && !m.DeletedBySender
            select new { Message = m, Receiver = receiver };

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
                MessageId = x.Message.MessageId,
                ReceiverFullName = x.Receiver != null ? x.Receiver.Name + " " + x.Receiver.Surname : x.Message.ReceiverEmail,
                ReceiverEmail = x.Message.ReceiverEmail,
                Subject = x.Message.Subject,
                MessageDetail = x.Message.MessageDetail,
                SendDate = x.Message.SendDate,
                IsRead = x.Message.IsRead,
                IsStarred = x.Message.IsStarred,
                CategoryName = x.Message.Category != null ? x.Message.Category.CategoryName : null
            })
            .ToListAsync();
    }

    public async Task<MessageDetailViewModel?> GetSentMessageDetailAsync(int messageId, string currentUserEmail)
    {
        var message = await _context.Messages
            .Include(m => m.Category)
            .FirstOrDefaultAsync(m => m.MessageId == messageId);

        if (message is null || message.SenderEmail != currentUserEmail || message.DeletedBySender)
            return null;

        var receiver = await _context.Users.FirstOrDefaultAsync(u => u.Email == message.ReceiverEmail);

        return new MessageDetailViewModel
        {
            MessageId = message.MessageId,
            SenderFullName = "Siz",
            SenderEmail = message.SenderEmail,
            ReceiverFullName = receiver != null ? $"{receiver.Name} {receiver.Surname}" : message.ReceiverEmail,
            ReceiverEmail = message.ReceiverEmail,
            Subject = message.Subject,
            MessageDetail = message.MessageDetail,
            SendDate = message.SendDate,
            IsRead = message.IsRead,
            CategoryName = message.Category?.CategoryName,
            Box = "Sendbox"
        };
    }

    public async Task MarkAsReadAsync(int messageId)
    {
        var message = await _context.Messages.FindAsync(messageId);
        if (message is null || message.IsRead) return;

        message.IsRead = true;
        await _context.SaveChangesAsync();
    }

    public async Task MarkAsUnreadAsync(int messageId)
    {
        var message = await _context.Messages.FindAsync(messageId);

        if (message is null || !message.IsRead) return;

        message.IsRead = false;
        await _context.SaveChangesAsync();
    }

    public async Task ReplyAsync(int originalMessageId, string currentUserEmail, string body)
    {
        var original = await _context.Messages.FindAsync(originalMessageId);
        if (original is null) return;

        var reply = new Message
        {
            SenderEmail = currentUserEmail,
            ReceiverEmail = original.SenderEmail,
            Subject = original.Subject.StartsWith("Re:") ? original.Subject : $"Re: {original.Subject}",
            MessageDetail = body,
            SendDate = DateTime.Now,
            CategoryId = original.CategoryId,
        };

        _context.Messages.Add(reply);
        await _context.SaveChangesAsync();
    }

    public async Task ForwardAsync(int originalMessageId, string currentUserEmail, string toEmail, string? note)
    {
        var original = await _context.Messages.FindAsync(originalMessageId);
        if (original is null) return;

        var forwardBody = string.IsNullOrWhiteSpace(note)
            ? original.MessageDetail
            : $"{note}\n\n---------- İletilen mesaj ----------\n{original.MessageDetail}";

        var forwarded = new Message
        {
            SenderEmail = currentUserEmail,
            ReceiverEmail = toEmail,
            Subject = original.Subject.StartsWith("Fwd:") ? original.Subject : $"Fwd: {original.Subject}",
            MessageDetail = forwardBody,
            SendDate = DateTime.Now,
            CategoryId = original.CategoryId
        };

        _context.Messages.Add(forwarded);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> SendMessageAsync(string senderEmail, string receiverEmail, string subject, string body)
    {
        var receiver = await _userManager.FindByEmailAsync(receiverEmail);
        if (receiver is null)
            return false;

        var message = new Message
        {
            SenderEmail = senderEmail,
            ReceiverEmail = receiverEmail,
            Subject = subject,
            MessageDetail = body,
            SendDate = DateTime.Now,
            CategoryId = 1
        };

        _context.Messages.Add(message);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<int> SaveDraftAsync(int? draftId, string senderEmail, string? receiverEmail, string? subject, string? body)
    {
        Message draft;

        if (draftId.HasValue)
        {
            draft = await _context.Messages
                .FirstOrDefaultAsync(m => m.MessageId == draftId.Value && m.SenderEmail == senderEmail && m.IsDraft);

            if (draft is null)
                throw new InvalidOperationException("Taslak bulunamadı.");
        }
        else
        {
            draft = new Message
            {
                SenderEmail = senderEmail,
                IsDraft = true,
                CategoryId = 1
            };
            _context.Messages.Add(draft);
        }

        draft.ReceiverEmail = receiverEmail;
        draft.Subject = subject ?? string.Empty;
        draft.MessageDetail = body ?? string.Empty;
        draft.SendDate = DateTime.Now;

        await _context.SaveChangesAsync();

        return draft.MessageId;

    }

    public async Task<List<DraftMessageViewModel>> GetDraftsAsync(string senderEmail, string? searchTerm = null)
    {
        var query = _context.Messages.Where(m => m.SenderEmail == senderEmail && m.IsDraft && !m.DeletedBySender);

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
                DraftId = m.MessageId,
                ReceiverEmail = m.ReceiverEmail,
                Subject = m.Subject,
                MessageDetail = m.MessageDetail,
                IsStarred = m.IsStarred,
                LastUpdated = m.SendDate
            })
            .ToListAsync();
    }

    public async Task<CreateMessageViewModel?> GetDraftDetailAsync(int draftId, string senderEmail)
    {
        var draft = await _context.Messages
            .FirstOrDefaultAsync(m => m.MessageId == draftId && m.SenderEmail == senderEmail && m.IsDraft);

        if (draft is null)
            return null;

        return new CreateMessageViewModel
        {
            DraftId = draft.MessageId,
            ReceiverEmail = draft.ReceiverEmail ?? string.Empty,
            Subject = draft.Subject,
            MessageDetail = draft.MessageDetail,
        };
    }

    public async Task<bool> SendDraftAsync(int draftId, string senderEmail, string receiverEmail, string subject, string body)
    {
        var receiver = await _userManager.FindByEmailAsync(receiverEmail);
        if (receiver is null)
            return false;

        var draft = await _context.Messages.FirstOrDefaultAsync(m => m.MessageId == draftId && m.SenderEmail == senderEmail && m.IsDraft);

        if (draft is null)
            return false;

        draft.ReceiverEmail = receiverEmail;
        draft.Subject = subject;
        draft.MessageDetail = body;
        draft.SendDate = DateTime.Now;
        draft.IsDraft = false;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<int> DeleteDraftsAsync(List<int> draftIds, string currentUserEmail)
    {
        if (draftIds is null || draftIds.Count == 0)
            return 0;

        var drafts = await _context.Messages
            .Where(m => draftIds.Contains(m.MessageId) && m.IsDraft && m.SenderEmail == currentUserEmail && !m.DeletedBySender)
            .ToListAsync();

        if (drafts.Count == 0)
            return 0;

        foreach (var draft in drafts)
            draft.DeletedBySender = true;

        await _context.SaveChangesAsync(); return drafts.Count;
    }

    public async Task<int> DeleteInboxMessagesAsync(List<int> messageIds, string receiverEmail)
    {
        if (messageIds is null || messageIds.Count == 0)
            return 0;

        var messages = await _context.Messages
            .Where(m => messageIds.Contains(m.MessageId) && m.ReceiverEmail == receiverEmail && !m.IsDraft && !m.DeletedByReceiver)
            .ToListAsync();

        if (messages.Count == 0)
            return 0;

        foreach (var message in messages)
            message.DeletedByReceiver = true;

        await _context.SaveChangesAsync();
        return messages.Count;
    }

    public async Task<int> DeleteSentMessagesAsync(List<int> messageIds, string senderEmail)
    {
        if (messageIds is null || messageIds.Count == 0)
            return 0;

        var messages = await _context.Messages
            .Where(m => messageIds.Contains(m.MessageId) && m.SenderEmail == senderEmail && !m.IsDraft && !m.DeletedBySender)
            .ToListAsync();

        if (messages.Count == 0)
            return 0;

        foreach (var message in messages)
        {
            message.DeletedBySender = true;
        }

        await _context.SaveChangesAsync();
        return messages.Count;
    }

    public async Task<List<TrashItemViewModel>> GetTrashAsync(string currentUserEmail, string? searchTerm = null)
    {
        var query = _context.Messages.Where(m =>
        (m.SenderEmail == currentUserEmail && m.DeletedBySender && !m.PurgedBySender) ||
        (!m.IsDraft && m.ReceiverEmail == currentUserEmail && m.DeletedByReceiver && !m.PurgedByReceiver));

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(m =>
                m.Subject.Contains(term) ||
                m.MessageDetail.Contains(term) ||
                (m.ReceiverEmail != null && m.ReceiverEmail.Contains(term)) ||
                m.SenderEmail.Contains(term));
        }

        var messages = await query.OrderByDescending(m => m.SendDate).ToListAsync();
        var result = new List<TrashItemViewModel>();

        foreach (var m in messages)
        {
            string category;
            string counterpartEmail;

            bool isSender = string.Equals(m.SenderEmail, currentUserEmail, StringComparison.OrdinalIgnoreCase);

            if (m.IsDraft)
            {
                category = "Taslak";
                counterpartEmail = m.ReceiverEmail ?? string.Empty;
            }
            else if (isSender)
            {
                category = "Giden";
                counterpartEmail = m.ReceiverEmail ?? string.Empty;
            }
            else
            {
                category = "Gelen";
                counterpartEmail = m.SenderEmail;
            }

            var counterpart = !string.IsNullOrWhiteSpace(counterpartEmail)
                ? await _context.Users.FirstOrDefaultAsync(u => u.Email == counterpartEmail)
                : null;

            result.Add(new TrashItemViewModel
            {
                MessageId = m.MessageId,
                Category = category,
                CounterpartEmail = counterpartEmail,
                CounterpartFullName = counterpart != null ? $"{counterpart.Name} {counterpart.Surname}" : counterpartEmail,
                Subject = m.Subject,
                MessageDetail = m.MessageDetail,
                SendDate = m.SendDate,
            });
        }

        return result;
    }

    public async Task<int> PermanentlyDeleteAsync(List<int> messageIds, string currentUserEmail)
    {
        if (messageIds is null || messageIds.Count == 0)
            return 0;

        var messages = await _context.Messages
            .Where(m => messageIds.Contains(m.MessageId) &&
                ((m.SenderEmail == currentUserEmail && m.DeletedBySender && !m.PurgedBySender) ||
                 (!m.IsDraft && m.ReceiverEmail == currentUserEmail && m.DeletedByReceiver && !m.PurgedByReceiver)))
            .ToListAsync();

        if (messages.Count == 0) return 0;

        var toHardDelete = new List<Message>();

        foreach (var m in messages)
        {
            bool isSender = string.Equals(m.SenderEmail, currentUserEmail, StringComparison.OrdinalIgnoreCase);
            bool isReceiver = string.Equals(m.ReceiverEmail, currentUserEmail, StringComparison.OrdinalIgnoreCase);

            if (isSender) m.PurgedBySender = true;
            else if (isReceiver) m.PurgedByReceiver = true;

            var fullyDisposable = m.IsDraft
                ? m.PurgedBySender
                : (m.PurgedBySender && m.PurgedByReceiver);

            if (fullyDisposable)
                toHardDelete.Add(m);
        }

        if (toHardDelete.Count > 0)
            _context.Messages.RemoveRange(toHardDelete);

        await _context.SaveChangesAsync();
        return messages.Count;
    }

    public async Task<int> RestoreAsync(List<int> messageIds, string currentUserEmail)
    {
        if (messageIds is null || messageIds.Count == 0)
            return 0;

        var messages = await _context.Messages
            .Where(m => messageIds.Contains(m.MessageId) &&
            ((m.SenderEmail == currentUserEmail && m.DeletedBySender && !m.PurgedBySender) ||
            (!m.IsDraft && m.ReceiverEmail == currentUserEmail && m.DeletedByReceiver && !m.PurgedByReceiver)))
            .ToListAsync();

        if (messages.Count == 0)
            return 0;

        foreach (var m in messages)
        {
            if (m.SenderEmail == currentUserEmail)
                m.DeletedBySender = false;

            if (!m.IsDraft && m.ReceiverEmail == currentUserEmail)
                m.DeletedByReceiver = false;
        }

        await _context.SaveChangesAsync();
        return messages.Count;

    }

    public async Task<MessageDetailViewModel> GetTrashDetailAsync(int messageId, string currentUserEmail)
    {
        var message = await _context.Messages
            .Include(m => m.Category)
            .FirstOrDefaultAsync(m => m.MessageId == messageId);

        if (message is null)
            return null;

        bool ownedAsSender = message.SenderEmail == currentUserEmail && message.DeletedBySender && !message.PurgedBySender;
        bool ownedAsReceiver = !message.IsDraft && message.ReceiverEmail == currentUserEmail && message.DeletedByReceiver && !message.PurgedByReceiver;

        if (!ownedAsSender && !ownedAsReceiver)
            return null;

        string originalCategory;
        string senderFullName;
        string? receiverFullName = null;

        if (message.IsDraft)
        {
            originalCategory = "Taslak";
            senderFullName = "Siz";
            if (!string.IsNullOrWhiteSpace(message.ReceiverEmail))
            {
                var receiver = await _context.Users.FirstOrDefaultAsync(u => u.Email == message.ReceiverEmail);
                receiverFullName = receiver != null ? $"{receiver.Name} {receiver.Surname}" : message.ReceiverEmail;
            }
        }
        else if (ownedAsSender)
        {
            originalCategory = "Giden";
            senderFullName = "Siz";
            var receiver = await _context.Users.FirstOrDefaultAsync(u => u.Email == message.ReceiverEmail);
            receiverFullName = receiver != null ? $"{receiver.Name} {receiver.Surname}" : message.ReceiverEmail;
        }
        else
        {
            originalCategory = "Gelen";
            var sender = await _context.Users.FirstOrDefaultAsync(u => u.Email == message.SenderEmail);
            senderFullName = sender != null ? $"{sender.Name} {sender.Surname}" : message.SenderEmail;
        }

        return new MessageDetailViewModel
        {
            MessageId = message.MessageId,
            SenderFullName = senderFullName,
            SenderEmail = message.SenderEmail,
            ReceiverFullName = receiverFullName,
            ReceiverEmail = message.ReceiverEmail,
            Subject = message.Subject,
            MessageDetail = message.MessageDetail,
            SendDate = message.SendDate,
            IsRead = message.IsRead,
            CategoryName = message.Category?.CategoryName,
            Box = "Trash",
            OriginalCategory = originalCategory
        };
    }

    public async Task<List<StarredMessageViewModel>> GetStarredAsync(string currentUserEmail, string? searchTerm = null)
    {
        var query = _context.Messages
            .Include(m => m.Category)
            .Where(m => m.IsStarred &&
                ((m.SenderEmail == currentUserEmail && !m.DeletedBySender) ||
                 (!m.IsDraft && m.ReceiverEmail == currentUserEmail && !m.DeletedByReceiver)));

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(m =>
                m.Subject.Contains(term) ||
                m.MessageDetail.Contains(term) ||
                m.SenderEmail.Contains(term) ||
                (m.ReceiverEmail != null && m.ReceiverEmail.Contains(term)));
        }

        var messages = await query.OrderByDescending(m => m.SendDate).ToListAsync();
        var result = new List<StarredMessageViewModel>();

        foreach (var m in messages)
        {
            bool isSender = string.Equals(m.SenderEmail, currentUserEmail, StringComparison.OrdinalIgnoreCase);

            string box;
            string counterpartEmail;

            if (m.IsDraft)
            {
                box = "Taslak";
                counterpartEmail = m.ReceiverEmail ?? string.Empty;
            }
            else if (isSender)
            {
                box = "Giden";
                counterpartEmail = m.ReceiverEmail ?? string.Empty;
            }
            else
            {
                box = "Gelen";
                counterpartEmail = m.SenderEmail;
            }

            var counterpart = !string.IsNullOrWhiteSpace(counterpartEmail)
                ? await _context.Users.FirstOrDefaultAsync(u => u.Email == counterpartEmail)
                : null;

            result.Add(new StarredMessageViewModel
            {
                MessageId = m.MessageId,
                Box = box,
                CounterpartEmail = counterpartEmail,
                CounterpartFullName = counterpart != null ? $"{counterpart.Name} {counterpart.Surname}" : counterpartEmail,
                Subject = m.Subject,
                MessageDetail = m.MessageDetail,
                SendDate = m.SendDate,
                IsRead = m.IsRead,
                CategoryName = m.Category?.CategoryName
            });
        }

        return result;
    }

    public async Task<int> UnstarMessagesAsync(List<int> messageIds, string currentUserEmail)
    {
        if (messageIds is null || messageIds.Count == 0)
            return 0;

        var messages = await _context.Messages
            .Where(m => messageIds.Contains(m.MessageId) && m.IsStarred &&
            ((m.SenderEmail == currentUserEmail && !m.DeletedBySender) ||
            (m.ReceiverEmail == currentUserEmail && !m.DeletedByReceiver)))
            .ToListAsync();

        if (messages.Count == 0) return 0;

        foreach (var message in messages)
            message.IsStarred = false;

        await _context.SaveChangesAsync();
        return messages.Count;
    }

    public async Task<bool> ToggleStarAsync(int messageId, string currentUserEmail)
    {
        var message = await _context.Messages.FirstOrDefaultAsync(m =>
        m.MessageId == messageId &&
        ((m.SenderEmail == currentUserEmail && !m.DeletedBySender) ||
        (m.ReceiverEmail == currentUserEmail && !m.DeletedByReceiver)));

        if (message is null)
            return false;

        message.IsStarred = !message.IsStarred;
        await _context.SaveChangesAsync();

        return message.IsStarred;
    }
}
