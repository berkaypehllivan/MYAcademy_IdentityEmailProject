using MYAcademy_IdentityEmailProject.ViewModels;

namespace MYAcademy_IdentityEmailProject.Services.Abstract;

public interface IStarredboxService
{
    Task<List<StarredMessageViewModel>> GetStarredAsync(string currentUserEmail, string? searchTerm = null, int? categoryId = null);
    Task<int> UnstarMessagesAsync(List<Guid> messageIds, string currentUserEmail);
}
