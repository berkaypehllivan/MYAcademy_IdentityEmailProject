using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MYAcademy_IdentityEmailProject.Context;
using MYAcademy_IdentityEmailProject.Entities;
using MYAcademy_IdentityEmailProject.Entities.Enums;
using MYAcademy_IdentityEmailProject.Services.Abstract;
using MYAcademy_IdentityEmailProject.ViewModels;

namespace MYAcademy_IdentityEmailProject.Services.Concrete;

public class MessageActionsService : IMessageActionsService
{
    private readonly EmailContext _context;
    private readonly UserManager<AppUser> _userManager;
    public MessageActionsService(EmailContext context, UserManager<AppUser> userManager)
    {
        _context = context;
        _userManager = userManager;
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

    public async Task ReplyAsync(Guid originalMessageId, string currentUserEmail, string body)
    {
        var original = await _context.Messages.FindAsync(originalMessageId);
        if (original is null) return;

        var sender = await _userManager.FindByEmailAsync(currentUserEmail);
        var receiver = await _userManager.FindByEmailAsync(original.SenderEmail);
        if (sender is null || receiver is null)
            return;

        var reply = new Message
        {
            Id = Guid.CreateVersion7(),
            SenderEmail = currentUserEmail,
            ReceiverEmail = original.SenderEmail,
            Subject = original.Subject.StartsWith("Re:") ? original.Subject : $"Re: {original.Subject}",
            MessageDetail = body,
            SendDate = DateTime.Now,
            Status = MessageStatus.Sent,
            CategoryId = original.CategoryId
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

    public async Task<bool> ToggleStarAsync(Guid messageId, string currentUserEmail)
    {
        var user = await _userManager.FindByEmailAsync(currentUserEmail);
        if (user == null) return false;

        var state = await _context.MessageUserStates
            .FirstOrDefaultAsync(s => s.MessageId == messageId && s.AppUserId == user.Id);

        if (state == null) return false;

        state.IsStarred = !state.IsStarred;
        await _context.SaveChangesAsync();
        return state.IsStarred;
    }

    public async Task<bool> CanAccessMessageAsync(Guid messageId, string currentUserEmail)
    {
        var user = await _userManager.FindByEmailAsync(currentUserEmail);
        if (user == null) return false;

        return await _context.MessageUserStates
            .AnyAsync(s => s.MessageId == messageId && s.AppUserId == user.Id && !s.IsDeleted);
    }

    public async Task<string?> GetOriginalSenderEmailAsync(Guid messageId)
    {
        var message = await _context.Messages.FindAsync(messageId);
        return message?.SenderEmail;
    }

    public async Task<List<UserSuggestionViewModel>> SearchRecipientsAsync(string term, string excludeEmail)
    {
        if (string.IsNullOrWhiteSpace(term))
            return new List<UserSuggestionViewModel>();

        var t = term.Trim();

        return await _context.Users
            .Where(u => u.Email != excludeEmail &&
            (u.Email.Contains(t) || u.Name.Contains(t) || u.Surname.Contains(t)))
            .OrderBy(u => u.Name)
            .Take(5)
            .Select(u => new UserSuggestionViewModel
            {
                Email = u.Email,
                FullName = u.Name + " " + u.Surname,
                ImageUrl = u.ImageUrl,
            })
            .ToListAsync();
    }
}
