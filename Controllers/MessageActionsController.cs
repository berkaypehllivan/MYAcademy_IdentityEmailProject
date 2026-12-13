using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_IdentityEmailProject.Entities;
using MYAcademy_IdentityEmailProject.Extensions;
using MYAcademy_IdentityEmailProject.Services.Abstract;
using MYAcademy_IdentityEmailProject.ViewModels;

namespace MYAcademy_IdentityEmailProject.Controllers;

public class MessageActionsController : BaseMessageController
{
    private readonly IInboxService _inboxService;
    private readonly IMessageActionsService _messageActionsService;
    private readonly ICategoryService _categoryService;
    public MessageActionsController(UserManager<AppUser> userManager, IInboxService inboxService, IMessageActionsService messageActionsService, ICategoryService categoryService) : base(userManager)
    {
        _inboxService = inboxService;
        _messageActionsService = messageActionsService;
        _categoryService = categoryService;
    }

    [HttpPost]
    public async Task<IActionResult> MarkRead(Guid id)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null) return RedirectToAction("SignIn", "Login");

        var canAccess = await _messageActionsService.CanAccessMessageAsync(id, currentUser.Email!);
        if (!canAccess) return RedirectToAction("Page403", "ErrorPages");

        await _inboxService.MarkAsReadAsync(id, currentUser.Email!);
        this.SetToastMessage("Mesaj okundu olarak işaretlendi.", ToastType.Info);

        return RedirectToAction("Inbox", "Inbox", new { selectedId = id });
    }

    [HttpPost]
    public async Task<IActionResult> MarkUnRead(Guid id)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null) return RedirectToAction("SignIn", "Login");

        var canAccess = await _messageActionsService.CanAccessMessageAsync(id, currentUser.Email!);
        if (!canAccess) return RedirectToAction("Page403", "ErrorPages");

        await _inboxService.MarkAsUnreadAsync(id, currentUser.Email!);
        this.SetToastMessage("Mesaj okunmadı olarak işaretlendi.", ToastType.Info);

        return RedirectToAction("Inbox", "Inbox", new { selectedId = id });
    }

    [HttpPost]
    public async Task<IActionResult> Reply(ReplyMessageViewModel model)
    {
        if (!ModelState.IsValid)
            return RedirectToAction("Inbox", "Inbox", new { selectedId = model.OriginalMessageId });

        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null)
            return RedirectToAction("SignIn", "Login");

        var canAccess = await _messageActionsService.CanAccessMessageAsync(model.OriginalMessageId, currentUser.Email!);
        if (!canAccess)
            return RedirectToAction("Page403", "ErrorPages");

        var newMessageId = await _messageActionsService.ReplyAsync(model.OriginalMessageId, currentUser.Email!, model.Body);
        if (newMessageId is null)
        {
            this.SetToastMessage("Yanıt gönderilemedi.", ToastType.Error);
            return RedirectToAction("Inbox", "Inbox", new { selectedId = model.OriginalMessageId });
        }

        await _categoryService.ReplaceCategoriesForMessageAsync(newMessageId.Value, model.SelectedCategoryIds);

        this.SetToastMessage("Yanıtınız gönderildi.", ToastType.Success);
        return RedirectToAction("Inbox", "Inbox", new { selectedId = model.OriginalMessageId });
    }

    [HttpPost]
    public async Task<IActionResult> Forward(ForwardMessageViewModel model)
    {
        IActionResult RedirectToBox() => model.Box switch
        {
            "Sendbox" => RedirectToAction("Sendbox", "Sendbox", new { selectedId = model.OriginalMessageId }),
            "Starredbox" => RedirectToAction("Starredbox", "Starredbox", new { selectedId = model.OriginalMessageId }),
            "Inbox" => RedirectToAction("Inbox", "Inbox", new { selectedId = model.OriginalMessageId })
        };
        if (!ModelState.IsValid)
            return RedirectToBox();

        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null)
            return RedirectToAction("SignIn", "Login");

        var canAccess = await _messageActionsService.CanAccessMessageAsync(model.OriginalMessageId, currentUser.Email!);
        if (!canAccess)
            return RedirectToAction("Page403", "ErrorPages");

        if (string.Equals(model.To, currentUser.Email, StringComparison.OrdinalIgnoreCase))
        {
            this.SetToastMessage("Kendinize mesaj iletemezsiniz.", ToastType.Error);
            return RedirectToBox();
        }

        var originalSenderEmail = await _messageActionsService.GetOriginalSenderEmailAsync(model.OriginalMessageId);
        if (string.Equals(model.To, originalSenderEmail, StringComparison.OrdinalIgnoreCase))
        {
            this.SetToastMessage("Bu mesajı zaten gönderen kişiye iletemezsiniz.", ToastType.Error);
            return RedirectToBox();
        }

        var newMessageId = await _messageActionsService.ForwardAsync(model.OriginalMessageId, currentUser.Email!, model.To, model.Note);
        if (newMessageId is null)
        {
            this.SetToastMessage("Mesaj iletilemedi.", ToastType.Error);
            return RedirectToBox();
        }

        await _categoryService.ReplaceCategoriesForMessageAsync(newMessageId.Value, model.SelectedCategoryIds);

        this.SetToastMessage($"{model.To} adresine iletildi.", ToastType.Success);
        return RedirectToBox();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStar(Guid id)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null) return Unauthorized();

        var isStarred = await _messageActionsService.ToggleStarAsync(id, currentUser.Email!);
        return Json(new { isStarred });
    }

    [HttpGet]
    public async Task<IActionResult> SearchRecipients(string term)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null) return Unauthorized();

        var suggestions = await _messageActionsService.SearchRecipientsAsync(term, currentUser.Email!);
        return Json(suggestions);
    }
}