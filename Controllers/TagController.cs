using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_IdentityEmailProject.Entities;
using MYAcademy_IdentityEmailProject.Extensions;
using MYAcademy_IdentityEmailProject.Services.Abstract;

namespace MYAcademy_IdentityEmailProject.Controllers;

public class TagController : BaseMessageController
{
    private readonly ITagService _tagService;

    public TagController(UserManager<AppUser> userManager, ITagService tagService) : base(userManager)
    {
        _tagService = tagService;
    }

    [HttpGet]
    public async Task<IActionResult> Tagged(int tagId, string? q, string? filter, Guid? selectedId)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null) return RedirectToAction("SignIn", "Login");

        var tag = await _tagService.GetTagByIdAsync(tagId, currentUser.Id);
        if (tag is null) return RedirectToAction("Inbox", "Inbox");

        var normalizedFilter = filter?.Trim().ToLowerInvariant() switch
        {
            "unread" => "unread",
            "starred" => "starred",
            _ => "all"
        };

        var messages = await _tagService.GetTagMessagesAsync(tagId, currentUser.Id, currentUser.Email!, q);

        ViewBag.CurrentFilter = normalizedFilter;
        ViewBag.CurrentTagId = tagId;
        ViewBag.CurrentTagName = tag.TagName;
        ViewBag.SelectedId = selectedId;
        ViewBag.UserTags = await _tagService.GetTagsForUserAsync(currentUser.Id);
        return View(messages);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateTag(string tagName, string? colorHex)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null) return RedirectToAction("SignIn", "Login");

        if (string.IsNullOrWhiteSpace(tagName))
        {
            this.SetToastMessage("Etiket adı boş olamaz.", ToastType.Error);
            return RedirectToAction("Inbox", "Inbox");
        }

        var tag = await _tagService.CreateTagAsync(currentUser.Id, tagName.Trim(), colorHex);
        this.SetToastMessage(
            tag is not null ? "Etiket oluşturma işlemi başarılı." : "Bu isimde bir etiket mevcut.",
            tag is not null ? ToastType.Success : ToastType.Error);

        return RedirectToAction("Inbox", "Inbox");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteTag(int tagId)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null) return RedirectToAction("SignIn", "Login");

        var deleted = await _tagService.DeleteTagAsync(currentUser.Id, tagId);
        this.SetToastMessage(
            deleted ? "Etiket silindi." : "Etiket bulunamadı.",
            deleted ? ToastType.Success : ToastType.Error);

        return RedirectToAction("Inbox", "Inbox");
    }

    [HttpPost]
    public async Task<IActionResult> ToggleTag(Guid messageId, int tagId)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null) return RedirectToAction("SignIn", "Login");

        var alreadyTagged = (await _tagService.GetTagsForMessageAsync(messageId, currentUser.Id))
            .Any(t => t.TagId == tagId);

        bool success;
        if (alreadyTagged)
            success = await _tagService.RemoveTagAsync(messageId, tagId, currentUser.Id);
        else
            success = await _tagService.AssignTagAsync(messageId, tagId, currentUser.Id);

        return Json(new { success, tagged = !alreadyTagged && success });
    }
}
