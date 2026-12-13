using MYAcademy_IdentityEmailProject.Entities;

namespace MYAcademy_IdentityEmailProject.Services.Abstract;

public interface ICategoryService
{
    Task<List<Category>> GetAllCategoriesAsync();
    Task<Category?> GetCategoryByIdAsync(int categoryId);
    Task<Category> CreateCategoryAsync(string categoryName, string? colorHex);
    Task<bool> UpdateCategoryAsync(int categoryId, string categoryName, string? colorHex);
    Task<bool> DeleteCategoryAsync(int categoryId);

    Task<bool> AssignCategoryAsync(Guid messageId, int categoryId);
    Task<bool> RemoveCategoryAsync(Guid messageId, int categoryId);
    Task<List<Category>> GetCategoriesForMessageAsync(Guid messageId);
    Task<List<CategoryItemViewModel>> GetCategoriesWithCountsForUserAsync(string userId);
    Task ReplaceCategoriesForMessageAsync(Guid messageId, List<int> categoryIds);
    Task<List<int>> GetCategoryIdsForMessageAsync(Guid messageId);
}
