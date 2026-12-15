using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_IdentityEmailProject.Entities;
using MYAcademy_IdentityEmailProject.Extensions;
using MYAcademy_IdentityEmailProject.Services.Abstract;

namespace MYAcademy_IdentityEmailProject.Controllers;

public class TrashboxController : BaseMessageController
{
    private readonly ITrashboxService _trashboxService;

    public TrashboxController(UserManager<AppUser> userManager, ITrashboxService trashboxService) : base(userManager)
    {
        _trashboxService = trashboxService;
    }

    [HttpGet]
    public async Task<IActionResult> Trashbox(string? q, int? categoryId, string? filter)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser == null)
            return RedirectToAction("SignIn", "Login");

        var trashItems = await _trashboxService.GetTrashAsync(currentUser.Email, q, categoryId);

        ViewBag.CurrentFilter = string.IsNullOrWhiteSpace(filter) ? "all" : filter;
        ViewBag.CurrentCategoryId = categoryId;
        return View(trashItems);
    }

    [HttpPost]
    public async Task<IActionResult> RestoreMessages(List<Guid> ids)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser == null)
            return RedirectToAction("SignIn", "Login");

        if (ids is null || ids.Count == 0)
            return RedirectToAction("Trashbox");

        var restoredCount = await _trashboxService.RestoreAsync(ids, currentUser.Email);

        if (restoredCount > 0)
            this.SetToastMessage($"{restoredCount} mesaj başarıyla geri yüklendi.", ToastType.Success);
        else
            this.SetToastMessage("Geri yüklenecek mesaj bulunamadı.", ToastType.Error);

        return RedirectToAction("Trashbox");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PermanentlyDelete(List<Guid> ids)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser == null)
            return RedirectToAction("SignIn", "Login");

        if (ids is null || ids.Count == 0)
            return RedirectToAction("Trashbox");

        var deletedCount = await _trashboxService.PermanentlyDeleteAsync(ids, currentUser.Email);

        if (deletedCount > 0)
            this.SetToastMessage($"{deletedCount} mesaj kalıcı olacak silindi.", ToastType.Success);

        return RedirectToAction("Trashbox");
    }
}
