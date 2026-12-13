using MYAcademy_IdentityEmailProject.ViewModels;

namespace MYAcademy_IdentityEmailProject.Services.Abstract;

public interface IMessageActionsService
{
    Task<Guid?> SendMessageAsync(string senderEmail, string receiverEmail, string subject, string body);
    Task<Guid?> ReplyAsync(Guid originalMessageId, string currentUserEmail, string body);
    Task<Guid?> ForwardAsync(Guid originalMessageId, string currentUserEmail, string toEmail, string? note);
    Task<bool> ToggleStarAsync(Guid messageId, string currentUserEmail);
    Task<bool> CanAccessMessageAsync(Guid messageId, string currentUserEmail);
    Task<string?> GetOriginalSenderEmailAsync(Guid messageId);
    Task<List<UserSuggestionViewModel>> SearchRecipientsAsync(string term, string excludeEmail);
}
