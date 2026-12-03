using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MYAcademy_IdentityEmailProject.Context;
using MYAcademy_IdentityEmailProject.Entities;
using MYAcademy_IdentityEmailProject.Entities.Enums;
using MYAcademy_IdentityEmailProject.Services.Abstract;
using MYAcademy_IdentityEmailProject.ViewModels;

namespace MYAcademy_IdentityEmailProject.Services.Concrete;

public class DraftboxService : IDraftboxService
{
    private readonly EmailContext _context;
    private readonly UserManager<AppUser> _userManager;

    public DraftboxService(UserManager<AppUser> userManager, EmailContext context)
    {
        _userManager = userManager;
        _context = context;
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
        if (draft == null) return null;

        return new CreateMessageViewModel
        {
            DraftId = draft.Id,
            ReceiverEmail = draft.ReceiverEmail ?? string.Empty,
            Subject = draft.Subject,
            MessageDetail = draft.MessageDetail,
        };
    }

    public async Task<Guid> SaveDraftAsync(Guid? draftId, string senderEmail, string? receiverEmail, string? subject, string? body)
    {
        Message draft;
        if (draftId.HasValue)
        {
            draft = await _context.Messages
                .FirstOrDefaultAsync(m => m.Id == draftId.Value && m.SenderEmail == senderEmail && m.Status == MessageStatus.Draft);

            if (draft == null)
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

    public async Task<bool> SendDraftAsync(Guid draftId, string senderEmail, string receiverEmail, string subject, string body)
    {
        var sender = await _userManager.FindByEmailAsync(senderEmail);
        var receiver = await _userManager.FindByEmailAsync(receiverEmail);

        if (sender == null || receiver == null) return false;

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
}
