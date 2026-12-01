using MYAcademy_IdentityEmailProject.ViewModels;

namespace MYAcademy_IdentityEmailProject.Services;

public interface IMessageService
{
    Task<List<InboxMessageViewModel>> GetInboxAsync(string receiverEmail, string? searchTerm = null, int? categoryId = null);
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

    Task<int> DeleteInboxMessagesAsync(List<int> messageIds, string receiverEmail);
    Task<int> DeleteSentMessagesAsync(List<int> messageIds, string senderEmail);
    Task<int> DeleteDraftsAsync(List<int> draftIds, string currentUserEmail);
    Task<List<TrashItemViewModel>> GetTrashAsync(string currentUserEmail, string? searchTerm = null);
    Task<int> PermanentlyDeleteAsync(List<int> messageIds, string currentUserEmail);
    Task<int> RestoreAsync(List<int> messageIds, string currentUserEmail);
    Task<MessageDetailViewModel?> GetTrashDetailAsync(int messageId, string currentUserEmail);

    Task<List<StarredMessageViewModel>> GetStarredAsync(string currentUserEmail, string? searchTerm = null);
    Task<int> UnstarMessagesAsync(List<int> messageIds, string currentUserEmail);
    Task<bool> ToggleStarAsync(int messageId, string currentUserEmail);
}
