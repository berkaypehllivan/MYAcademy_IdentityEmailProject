using MYAcademy_IdentityEmailProject.Models;
using MYAcademy_IdentityEmailProject.ViewModels;

namespace MYAcademy_IdentityEmailProject.Services;

public interface IMessageService
{
    Task<List<InboxMessageViewModel>> GetInboxAsync(string receiverEmail, string? searchTerml = null);
    Task<List<SentMessageViewModel>> GetSentMessagesAsync(string senderEmail, string? searchTerm = null);
    Task<MessageDetailViewModel?> GetMessageDetailAsync(int messageId, string currentUserEmail);
    Task<MessageDetailViewModel?> GetSentMessageDetailAsync(int messageId, string currentUserEmail);
    Task<bool> SendMessageAsync(string senderEmail, string receiverEmail, string subject, string body);
    Task MarkAsReadAsync(int messageId);
    Task MarkAsUnreadAsync(int messageId);
    Task ReplyAsync(int originalMessageId, string currentUserEmail, string body);
    Task ForwardAsync(int originalMessageId, string currentUserEmail, string toEmail, string? note);
    Task<int> SaveDraftAsync(int? draftId, string senderEmail, string? receiverEmail, string? subject, string? body);
    Task<List<DraftMessageViewModel>> GetDraftsAsync(string senderEmail, string? searchTerm = null);
    Task<CreateMessageViewModel?> GetDraftDetailAsync(int draftId, string senderEmail);
    Task<bool> SendDraftAsync(int draftId, string senderEmail, string receiverEmail, string subject, string body);
    Task<bool> DeleteDraftAsync(int draftId, string senderEmail);
}
