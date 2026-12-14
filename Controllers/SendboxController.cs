using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_IdentityEmailProject.Entities;
using MYAcademy_IdentityEmailProject.Extensions;
using MYAcademy_IdentityEmailProject.Services.Abstract;

namespace MYAcademy_IdentityEmailProject.Controllers;

public class SendboxController : BaseMessageController
{
    private readonly ISendboxService _sendboxService;
    private readonly ICategoryService _categoryService;
    private readonly ITagService _tagService;
    public SendboxController(UserManager<AppUser> userManager, ISendboxService sendboxService, ICategoryService categoryService, ITagService tagService) : base(userManager)
    {
        _sendboxService = sendboxService;
        _categoryService = categoryService;
        _tagService = tagService;
    }

    [HttpGet]
    public async Task<IActionResult> Sendbox(string? q, string? filter, int? categoryId, Guid? selectedId)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null)
            return RedirectToAction("SignIn", "Login");

        var messages = await _sendboxService.GetSentMessagesAsync(currentUser.Email!, q, categoryId);

        ViewBag.CurrentFilter = string.IsNullOrWhiteSpace(filter) ? "all" : filter;
        ViewBag.CurrentCategoryId = categoryId;
        ViewBag.SelectedId = selectedId;
        ViewBag.AvailableCategories = await _categoryService.GetAllCategoriesAsync();
        ViewBag.UserTags = await _tagService.GetTagsForUserAsync(currentUser.Id);
        return View(messages);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSentMessages(List<Guid> ids)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null)
            return RedirectToAction("SignIn", "Login");

        if (ids is null || ids.Count == 0)
            return RedirectToAction("Sendbox");

        var deletedCount = await _sendboxService.DeleteSentMessagesAsync(ids, currentUser.Email!);

        if (deletedCount > 0)
            this.SetToastMessage($"{deletedCount} mesaj çöp kutusuna taşındı.", ToastType.Info);

        return RedirectToAction("Sendbox");
    }
}
