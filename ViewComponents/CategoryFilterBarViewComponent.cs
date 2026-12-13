using Microsoft.AspNetCore.Mvc;
using MYAcademy_IdentityEmailProject.Services.Abstract;
using MYAcademy_IdentityEmailProject.ViewModels;

namespace MYAcademy_IdentityEmailProject.ViewComponents;

public class CategoryFilterBarViewComponent : ViewComponent
{
    private readonly ICategoryService _categoryService;

    public CategoryFilterBarViewComponent(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    public async Task<IViewComponentResult> InvokeAsync(string actionName, int? currentCategoryId, string? currentFilter, string? currentQuery)
    {
        var categories = await _categoryService.GetAllCategoriesAsync();

        Dictionary<string, string> BuildRouteValues(int? categoryId)
        {
            var values = new Dictionary<string, string>();
            if (!string.IsNullOrWhiteSpace(currentFilter) && currentFilter != "all")
                values["filter"] = currentFilter;
            if (!string.IsNullOrWhiteSpace(currentQuery))
                values["q"] = currentQuery;
            if (categoryId.HasValue)
                values["categoryId"] = categoryId.Value.ToString();
            return values;
        }

        var chips = new List<CategoryFilterChip>
        {
            new() {Label = "Tüm Kategoriler",IsActive = !currentCategoryId.HasValue, RouteValues = BuildRouteValues(null)}
        };

        chips.AddRange(categories.Select(c => new CategoryFilterChip
        {
            Label = c.CategoryName,
            ColorHex = c.ColorHex,
            IsActive = currentCategoryId == c.CategoryId,
            RouteValues = BuildRouteValues(c.CategoryId)
        }));

        return View(new CategoryFilterBarViewModel { ActionName = actionName, Chips = chips });
    }
}
