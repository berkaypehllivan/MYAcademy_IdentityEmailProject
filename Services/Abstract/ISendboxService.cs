using MYAcademy_IdentityEmailProject.ViewModels;

namespace MYAcademy_IdentityEmailProject.Services.Abstract;

public interface ISendboxService
{
    Task<List<SentMessageViewModel>> GetSentMessagesAsync(string senderEmail, string? searchTerm = null, int? categoryId = null);
    Task<MessageDetailViewModel?> GetSentMessageDetailAsync(Guid messageId, string currentUserEmail);
    Task<int> DeleteSentMessagesAsync(List<Guid> messageIds, string senderEmail);
}
