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
    private readonly ISendboxService _sendboxService;
    private readonly ITrashboxService _trashboxService;
    private readonly IMessageActionsService _messageActionsService;
    public MessageActionsController(UserManager<AppUser> userManager, IInboxService inboxService, ISendboxService sendboxService, ITrashboxService trashboxService, IMessageActionsService messageActionsService) : base(userManager)
    {
        _inboxService = inboxService;
        _sendboxService = sendboxService;
        _trashboxService = trashboxService;
        _messageActionsService = messageActionsService;
    }

    [HttpGet("Message/{box:regex(^(Inbox|Sendbox|Trashbox|Starredbox)$)}/MessageDetail/{id:guid}", Name = "MessageDetailByBox")]
    public async Task<IActionResult> MessageDetail(string box, Guid id)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser == null)
            return RedirectToAction("SignIn", "Login");

        MessageDetailViewModel? detail;
        if (string.Equals(box, "Inbox", StringComparison.OrdinalIgnoreCase))
            detail = await _inboxService.GetMessageDetailAsync(id, currentUser.Email!);
        else if (string.Equals(box, "Sendbox", StringComparison.OrdinalIgnoreCase))
            detail = await _sendboxService.GetSentMessageDetailAsync(id, currentUser.Email!);
        else if (string.Equals(box, "Starredbox", StringComparison.OrdinalIgnoreCase))
            detail = await _inboxService.GetMessageDetailAsync(id, currentUser.Email!)
                     ?? await _sendboxService.GetSentMessageDetailAsync(id, currentUser.Email!);
        else
            detail = await _trashboxService.GetTrashDetailAsync(id, currentUser.Email!);

        if (detail is null)
            return RedirectToAction("Page403", "ErrorPages");

        ViewBag.SourceBox = box;
        return View(detail);
    }

    [HttpPost]
    public async Task<IActionResult> MarkRead(Guid id)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null) return RedirectToAction("SignIn", "Login");

        var detail = await _inboxService.GetMessageDetailAsync(id, currentUser.Email!);
        if (detail is null) return RedirectToAction("Page403", "ErrorPages");

        await _inboxService.MarkAsReadAsync(id, currentUser.Email!);
        this.SetToastMessage("Mesaj okundu olarak işaretlendi.", ToastType.Info);

        return RedirectToRoute("MessageDetailByBox", new { box = "Inbox", id });
    }

    [HttpPost]
    public async Task<IActionResult> MarkUnRead(Guid id)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null) return RedirectToAction("SignIn", "Login");

        var detail = await _inboxService.GetMessageDetailAsync(id, currentUser.Email!);
        if (detail is null) return RedirectToAction("Page403", "ErrorPages");

        await _inboxService.MarkAsUnreadAsync(id, currentUser.Email!);
        this.SetToastMessage("Mesaj okunmadı olarak işaretlendi.", ToastType.Info);

        return RedirectToRoute("MessageDetailByBox", new { box = "Inbox", id });
    }

    [HttpPost]
    public async Task<IActionResult> Reply(ReplyMessageViewModel model)
    {
        if (!ModelState.IsValid)
            return RedirectToRoute("MessageDetailByBox", new { box = "Inbox", id = model.OriginalMessageId });

        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null)
            return RedirectToAction("SignIn", "Login");

        var detail = await _inboxService.GetMessageDetailAsync(model.OriginalMessageId, currentUser.Email!);
        if (detail is null)
            return RedirectToAction("Page403", "ErrorPages");

        await _messageActionsService.ReplyAsync(model.OriginalMessageId, currentUser.Email!, model.Body);
        this.SetToastMessage("Yanıtınız gönderildi.", ToastType.Success);

        return RedirectToRoute("MessageDetailByBox", new { box = "Inbox", id = model.OriginalMessageId });
    }

    [HttpPost]
    public async Task<IActionResult> Forward(ForwardMessageViewModel model)
    {
        if (!ModelState.IsValid)
            return RedirectToRoute("MessageDetailByBox", new { box = model.Box, id = model.OriginalMessageId });

        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null)
            return RedirectToAction("SignIn", "Login");

        var canAccess = await _messageActionsService.CanAccessMessageAsync(model.OriginalMessageId, currentUser.Email!);
        if (!canAccess)
            return RedirectToAction("Page403", "ErrorPages");

        if (string.Equals(model.To, currentUser.Email, StringComparison.OrdinalIgnoreCase))
        {
            this.SetToastMessage("Kendinize mesaj iletemezsiniz.", ToastType.Error);
            return RedirectToRoute("MessageDetailByBox", new { box = model.Box, id = model.OriginalMessageId });
        }

        var originalSenderEmail = await _messageActionsService.GetOriginalSenderEmailAsync(model.OriginalMessageId);
        if (string.Equals(model.To, originalSenderEmail, StringComparison.OrdinalIgnoreCase))
        {
            this.SetToastMessage("Bu mesajı zaten gönderen kişiye iletemezsiniz.", ToastType.Error);
            return RedirectToRoute("MessageDetailByBox", new { box = model.Box, id = model.OriginalMessageId });
        }

        await _messageActionsService.ForwardAsync(model.OriginalMessageId, currentUser.Email!, model.To, model.Note);
        this.SetToastMessage($"{model.To} adresine iletildi.", ToastType.Success);

        return RedirectToRoute("MessageDetailByBox", new { box = model.Box, id = model.OriginalMessageId });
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
