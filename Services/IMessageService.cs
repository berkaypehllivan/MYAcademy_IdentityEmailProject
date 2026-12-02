using MYAcademy_IdentityEmailProject.ViewModels;

namespace MYAcademy_IdentityEmailProject.Services;

public interface IMessageService
{
    Task<List<InboxMessageViewModel>> GetInboxAsync(string receiverEmail, string? searchTerm = null, int? categoryId = null);
    Task<List<SentMessageViewModel>> GetSentMessagesAsync(string senderEmail, string? searchTerm = null);
    Task<MessageDetailViewModel?> GetMessageDetailAsync(Guid messageId, string currentUserEmail);
    Task<MessageDetailViewModel?> GetSentMessageDetailAsync(Guid messageId, string currentUserEmail);
    Task<bool> SendMessageAsync(string senderEmail, string receiverEmail, string subject, string body);
    Task MarkAsReadAsync(Guid messageId, string currentUserEmail);
    Task MarkAsUnreadAsync(Guid messageId, string currentUserEmail);
    Task ReplyAsync(Guid originalMessageId, string currentUserEmail, string body);
    Task ForwardAsync(Guid originalMessageId, string currentUserEmail, string toEmail, string? note);
    Task<Guid> SaveDraftAsync(Guid? draftId, string senderEmail, string? receiverEmail, string? subject, string? body);
    Task<List<DraftMessageViewModel>> GetDraftsAsync(string senderEmail, string? searchTerm = null);
    Task<CreateMessageViewModel?> GetDraftDetailAsync(Guid draftId, string senderEmail);
    Task<bool> SendDraftAsync(Guid draftId, string senderEmail, string receiverEmail, string subject, string body);

    Task<int> DeleteInboxMessagesAsync(List<Guid> messageIds, string receiverEmail);
    Task<int> DeleteSentMessagesAsync(List<Guid> messageIds, string senderEmail);
    Task<int> DeleteDraftsAsync(List<Guid> draftIds, string currentUserEmail);
    Task<List<TrashItemViewModel>> GetTrashAsync(string currentUserEmail, string? searchTerm = null);
    Task<int> PermanentlyDeleteAsync(List<Guid> messageIds, string currentUserEmail);
    Task<int> RestoreAsync(List<Guid> messageIds, string currentUserEmail);
    Task<MessageDetailViewModel?> GetTrashDetailAsync(Guid messageId, string currentUserEmail);

    Task<List<StarredMessageViewModel>> GetStarredAsync(string currentUserEmail, string? searchTerm = null);
    Task<int> UnstarMessagesAsync(List<Guid> messageIds, string currentUserEmail);
    Task<bool> ToggleStarAsync(Guid messageId, string currentUserEmail);
    Task<bool> CanAccessMessageAsync(Guid messageId, string currentUserEmail);
}
