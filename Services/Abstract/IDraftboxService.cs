using MYAcademy_IdentityEmailProject.ViewModels;

namespace MYAcademy_IdentityEmailProject.Services.Abstract;

public interface IDraftboxService
{
    Task<List<DraftMessageViewModel>> GetDraftsAsync(string senderEmail, string? searchTerm = null);
    Task<CreateMessageViewModel?> GetDraftDetailAsync(Guid draftId, string senderEmail);
    Task<int> DeleteDraftsAsync(List<Guid> draftIds, string currentUserEmail);
    Task<Guid> SaveDraftAsync(Guid? draftId, string senderEmail, string? receiverEmail, string? subject, string? body);
    Task<bool> SendDraftAsync(Guid draftId, string senderEmail, string receiverEmail, string subject, string body);
}
