using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_IdentityEmailProject.Entities;
using MYAcademy_IdentityEmailProject.Extensions;
using MYAcademy_IdentityEmailProject.Services.Abstract;

namespace MYAcademy_IdentityEmailProject.Controllers;

public class StarredboxController : BaseMessageController
{
    private readonly IStarredboxService _starredboxService;
    private readonly ICategoryService _categoryService;

    public StarredboxController(UserManager<AppUser> userManager, IStarredboxService starredboxService, ICategoryService categoryService) : base(userManager)
    {
        _starredboxService = starredboxService;
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<IActionResult> Starredbox(string? q, string? filter, int? categoryId, Guid? selectedId)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser == null)
            return RedirectToAction("SignIn", "Login");

        var starredMessages = await _starredboxService.GetStarredAsync(currentUser.Email!, q, categoryId);

        ViewBag.CurrentFilter = string.IsNullOrWhiteSpace(filter) ? "all" : filter;
        ViewBag.CurrentCategoryId = categoryId;
        ViewBag.SelectedId = selectedId;
        ViewBag.AvailableCategories = await _categoryService.GetAllCategoriesAsync();
        return View(starredMessages);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UnstarMessages(List<Guid> ids)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser == null)
            return RedirectToAction("SignIn", "Login");

        if (ids is null || ids.Count == 0)
            return RedirectToAction("Starredbox");

        var unstarredCount = await _starredboxService.UnstarMessagesAsync(ids, currentUser.Email!);

        if (unstarredCount > 0)
            this.SetToastMessage($"{unstarredCount} mesaj yıldızlılardan çıkarıldı.", ToastType.Info);

        return RedirectToAction("Starredbox");
    }
}
