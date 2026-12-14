using MYAcademy_IdentityEmailProject.Entities;
using MYAcademy_IdentityEmailProject.ViewModels;

namespace MYAcademy_IdentityEmailProject.Services.Abstract;

public interface ITagService
{
    Task<List<Tag>> GetTagsForUserAsync(string userId);
    Task<Tag?> CreateTagAsync(string userId, string tagName, string? colorHex);
    Task<bool> DeleteTagAsync(string userId, int tagId);

    Task<bool> AssignTagAsync(Guid messageId, int tagId, string userId);
    Task<bool> RemoveTagAsync(Guid messageId, int tagId, string userId);
    Task<List<Tag>> GetTagsForMessageAsync(Guid messageId, string userId);
    Task<Tag?> GetTagByIdAsync(int tagId, string userId);
    Task<List<InboxMessageViewModel>> GetTagMessagesAsync(int tagId, string userId, string userEmail, string? searchTerm = null);

}
