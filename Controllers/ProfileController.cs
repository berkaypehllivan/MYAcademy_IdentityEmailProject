using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_IdentityEmailProject.Entities;
using MYAcademy_IdentityEmailProject.Extensions;
using MYAcademy_IdentityEmailProject.Services.Abstract;
using MYAcademy_IdentityEmailProject.ViewModels;

namespace MYAcademy_IdentityEmailProject.Controllers;

public class ProfileController : BaseMessageController
{
    private readonly IProfileService _profileService;

    public ProfileController(UserManager<AppUser> userManager, IProfileService profileService) : base(userManager)
    {
        _profileService = profileService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string tab = "general")
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null)
            return RedirectToAction("SignIn", "Login");

        var model = await _profileService.GetProfileAsync(currentUser.Id, tab);
        if (model is null)
            return RedirectToAction("Page403", "ErrorPages");

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProfile([Bind(Prefix = "ProfileInfo")] UpdateProfileViewModel model)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null)
            return RedirectToAction("SignIn", "Login");

        if (!ModelState.IsValid)
            return await ReloadWithErrors(currentUser.Id, "general", profileInfo: model);

        var (succeeded, errorMessage) = await _profileService.UpdateProfileAsync(currentUser.Id, model);
        if (!succeeded)
            return await ReloadWithErrors(currentUser.Id, "general", profileInfo: model, errorMessage);

        this.SetToastMessage("Profil bilgileriniz güncellendi.", ToastType.Success);
        return RedirectToAction("Index", new { tab = "general" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword([Bind(Prefix = "PasswordInfo")] ChangePasswordViewModel model)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null)
            return RedirectToAction("SignIn", "Login");

        if (!ModelState.IsValid)
            return await ReloadWithErrors(currentUser.Id, "security");

        var (succeeded, errorMessage) = await _profileService.ChangePasswordAsync(currentUser.Id, model);
        if (!succeeded)
            return await ReloadWithErrors(currentUser.Id, "security", errorMessage: errorMessage);

        this.SetToastMessage("Şifreniz başarıyla değiştirildi.", ToastType.Success);
        return RedirectToAction("Index", new { tab = "security" });

    }

    private async Task<IActionResult> ReloadWithErrors(string userId, string activeTab, UpdateProfileViewModel? profileInfo = null, string? errorMessage = null)
    {
        var fullModel = await _profileService.GetProfileAsync(userId, activeTab);
        if (fullModel is null)
            return RedirectToAction("Page403", "ErrorPages");

        if (profileInfo is not null)
            fullModel.ProfileInfo = profileInfo;

        this.SetToastMessage(errorMessage ?? "Lütfen formdaki hataları düzeltin.", ToastType.Error);
        return View("Index", fullModel);
    }
}
