using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_IdentityEmailProject.Entities;
using MYAcademy_IdentityEmailProject.Extensions;
using MYAcademy_IdentityEmailProject.Services.Abstract;

namespace MYAcademy_IdentityEmailProject.Controllers;

public class InboxController : BaseMessageController
{
    private readonly IInboxService _inboxService;
    private readonly ICategoryService _categoryService;
    private readonly ITagService _tagService;
    public InboxController(UserManager<AppUser> userManager, IInboxService inboxService, ICategoryService categoryService, ITagService tagService) : base(userManager)
    {
        _inboxService = inboxService;
        _categoryService = categoryService;
        _tagService = tagService;
    }

    [HttpGet]
    public async Task<IActionResult> Inbox(string? q, string? filter, int? categoryId, Guid? selectedId)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null)
            return RedirectToAction("SignIn", "Login");

        var messages = await _inboxService.GetInboxAsync(currentUser.Email!, q, categoryId);

        ViewBag.CurrentFilter = string.IsNullOrWhiteSpace(filter) ? "all" : filter;
        ViewBag.CurrentCategoryId = categoryId;
        ViewBag.SelectedId = selectedId;
        ViewBag.AvailableCategories = await _categoryService.GetAllCategoriesAsync();
        ViewBag.UserTags = await _tagService.GetTagsForUserAsync(currentUser.Id);
        return View(messages);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteInboxMessages(List<Guid> ids)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null)
            return RedirectToAction("SignIn", "Login");

        if (ids is null || ids.Count == 0)
            return RedirectToAction("Inbox");

        var deletedCount = await _inboxService.DeleteInboxMessagesAsync(ids, currentUser.Email!);

        if (deletedCount > 0)
            this.SetToastMessage($"{deletedCount} mesaj çöp kutusuna taşındı.", ToastType.Info);

        return RedirectToAction("Inbox");
    }
}
