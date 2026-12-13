using MYAcademy_IdentityEmailProject.ViewModels;

namespace MYAcademy_IdentityEmailProject.Services.Abstract;

public interface ITrashboxService
{
    Task<List<TrashItemViewModel>> GetTrashAsync(string currentUserEmail, string? searchTerm = null, int? categoryId = null);
    Task<MessageDetailViewModel?> GetTrashDetailAsync(Guid messageId, string currentUserEmail);
    Task<int> RestoreAsync(List<Guid> messageIds, string currentUserEmail);
    Task<int> PermanentlyDeleteAsync(List<Guid> messageIds, string currentUserEmail);
}
