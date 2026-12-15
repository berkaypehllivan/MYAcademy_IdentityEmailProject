using MYAcademy_IdentityEmailProject.ViewModels;

namespace MYAcademy_IdentityEmailProject.Services.Abstract;

public interface IInboxService
{
    Task<List<InboxMessageViewModel>> GetInboxAsync(string receiverEmail, string? searchTerm = null, int? categoryId = null);
    Task<MessageDetailViewModel?> GetMessageDetailAsync(Guid messageId, string currentUserEmail);
    Task<int> DeleteInboxMessagesAsync(List<Guid> messageIds, string receiverEmail);
    Task MarkAsReadAsync(Guid messageId, string currentUserEmail);
    Task MarkAsUnreadAsync(Guid messageId, string currentUserEmail);

    Task<NavbarNotificationViewModel> GetNavbarNotificationsAsync(string receiverEmail, int take = 5);
}
