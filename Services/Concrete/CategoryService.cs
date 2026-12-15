using Microsoft.EntityFrameworkCore;
using MYAcademy_IdentityEmailProject.Context;
using MYAcademy_IdentityEmailProject.Entities;
using MYAcademy_IdentityEmailProject.Services.Abstract;

namespace MYAcademy_IdentityEmailProject.Services.Concrete;

public class CategoryService : ICategoryService
{
    private readonly EmailContext _context;

    public CategoryService(EmailContext context)
    {
        _context = context;
    }
    public async Task<List<Category>> GetAllCategoriesAsync()
    {
        return await _context.Categories
            .OrderBy(c => c.CategoryName)
            .ToListAsync();
    }

    public async Task<Category> CreateCategoryAsync(string categoryName, string? colorHex)
    {
        var category = new Category
        {
            CategoryName = categoryName,
            ColorHex = colorHex
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
        return category;
    }

    public async Task<Category?> GetCategoryByIdAsync(int categoryId)
    {
        return await _context.Categories.FindAsync(categoryId);
    }

    public async Task<bool> AssignCategoryAsync(Guid messageId, int categoryId)
    {
        var alreadyAssigned = await _context.MessageCategories
            .AnyAsync(mc => mc.MessageId == messageId && mc.CategoryId == categoryId);
        if (alreadyAssigned) return true;


        var messageExists = await _context.Messages.AnyAsync(m => m.Id == messageId);
        var categoryExisits = await _context.Categories.AnyAsync(c => c.CategoryId == categoryId);
        if (!messageExists || !categoryExisits) return false;

        _context.MessageCategories.Add(new MessageCategory
        {
            MessageId = messageId,
            CategoryId = categoryId,
        });

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteCategoryAsync(int categoryId)
    {
        var category = await _context.Categories.FindAsync(categoryId);
        if (category is null) return false;

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<Category>> GetCategoriesForMessageAsync(Guid messageId)
    {
        return await _context.MessageCategories
            .Where(mc => mc.MessageId == messageId)
            .Select(mc => mc.Category)
            .ToListAsync();
    }

    public async Task<List<CategoryItemViewModel>> GetCategoriesWithCountsForUserAsync(string userId)
    {
        return await _context.Categories
            .Select(c => new CategoryItemViewModel
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName,
                MessageCount = c.MessageCategories
                .Count(mc => mc.Message.UserStates
                .Any(s => s.AppUserId == userId && !s.IsDeleted))
            })
            .ToListAsync();
    }

    public async Task<bool> RemoveCategoryAsync(Guid messageId, int categoryId)
    {
        var link = await _context.MessageCategories
            .FirstOrDefaultAsync(mc => mc.MessageId == messageId && mc.CategoryId == categoryId);
        if (link is null) return false;

        _context.MessageCategories.Remove(link);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateCategoryAsync(int categoryId, string categoryName, string? colorHex)
    {
        var category = await _context.Categories.FindAsync(categoryId);
        if (category is null) return false;

        category.CategoryName = categoryName;
        category.ColorHex = colorHex;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task ReplaceCategoriesForMessageAsync(Guid messageId, List<int> categoryIds)
    {
        var existing = await _context.MessageCategories
            .Where(mc => mc.MessageId == messageId)
            .ToListAsync();

        _context.MessageCategories.RemoveRange(existing);

        if (categoryIds is { Count: > 0 })
        {
            var validCategoryIds = await _context.Categories
                .Where(c => categoryIds.Contains(c.CategoryId))
                .Select(c => c.CategoryId)
                .ToListAsync();

            _context.MessageCategories.AddRange(
                validCategoryIds.Select(id => new MessageCategory { MessageId = messageId, CategoryId = id }));
        }
        await _context.SaveChangesAsync();
    }

    public async Task<List<int>> GetCategoryIdsForMessageAsync(Guid messageId)
    {
        return await _context.MessageCategories
            .Where(mc => mc.MessageId == messageId)
            .Select(mc => mc.CategoryId)
            .ToListAsync();
    }
}
