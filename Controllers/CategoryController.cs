using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MYAcademy_IdentityEmailProject.Entities;
using MYAcademy_IdentityEmailProject.Extensions;
using MYAcademy_IdentityEmailProject.Services.Abstract;

namespace MYAcademy_IdentityEmailProject.Controllers;

public class CategoryController : BaseMessageController
{
    private const string ManagerEmail = "berkaypehlivan75@gmail.com";
    private readonly ICategoryService _categoryService;
    public CategoryController(UserManager<AppUser> userManager, ICategoryService categoryService) : base(userManager)
    {
        _categoryService = categoryService;
    }
    private static bool IsAuthorized(AppUser user) =>
        string.Equals(user.Email, ManagerEmail, StringComparison.OrdinalIgnoreCase);

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null) return RedirectToAction("SignIn", "Login");
        if (!IsAuthorized(currentUser)) return RedirectToAction("Page403", "ErrorPages");

        var categories = await _categoryService.GetAllCategoriesAsync();
        return View(categories);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCategory(string categoryName, string? colorHex)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null) return RedirectToAction("SignIn", "Login");
        if (!IsAuthorized(currentUser)) return RedirectToAction("Page403", "ErrorPages");

        if (string.IsNullOrWhiteSpace(categoryName))
        {
            this.SetToastMessage("Kategori adı boş bırakalamaz.", ToastType.Error);
            return RedirectToAction("Index");
        }

        await _categoryService.CreateCategoryAsync(categoryName.Trim(), colorHex);
        this.SetToastMessage("Kategori oluşturma işlemi başarılı.", ToastType.Success);
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateCategory(int categoryId, string categoryName, string? colorHex)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null) return RedirectToAction("SignIn", "Login");
        if (!IsAuthorized(currentUser)) return RedirectToAction("Page403", "ErrorPages");

        var updated = await _categoryService.UpdateCategoryAsync(categoryId, categoryName.Trim(), colorHex);
        this.SetToastMessage(
            updated ? "Kategori güncellendi." : "Kategori bulunamadı.",
            updated ? ToastType.Success : ToastType.Error);

        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(int categoryId)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null) return RedirectToAction("SignIn", "Login");
        if (!IsAuthorized(currentUser)) return RedirectToAction("Page403", "ErrorPages");

        try
        {
            var deleted = await _categoryService.DeleteCategoryAsync(categoryId);
            this.SetToastMessage(
                deleted ? "Kategori silme işlemi başarılı." : "Kategori bulunamadı.",
                deleted ? ToastType.Success : ToastType.Error);
        }
        catch (DbUpdateException)
        {
            this.SetToastMessage("Bu kategoriye atanmış mesajlar olduğu için silinemedi.", ToastType.Error);
        }

        return RedirectToAction("Index");
    }
}
