using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_IdentityEmailProject.Context;
using MYAcademy_IdentityEmailProject.Entities;
using MYAcademy_IdentityEmailProject.Extensions;
using MYAcademy_IdentityEmailProject.Models;
using MYAcademy_IdentityEmailProject.Services;
using MYAcademy_IdentityEmailProject.ViewModels;

namespace MYAcademy_IdentityEmailProject.Controllers;

public class MessageController : Controller
{
    private readonly EmailContext _context;
    private readonly IMessageService _messageService;
    private readonly UserManager<AppUser> _userManager;

    public MessageController(EmailContext context, UserManager<AppUser> userManager, IMessageService messageService)
    {
        _context = context;
        _userManager = userManager;
        _messageService = messageService;
    }

    public async Task<IActionResult> Inbox(string? q, string? filter, int? categoryId)
    {
        var currentUser = await _userManager.GetUserAsync(User);

        if (currentUser is null)
            return RedirectToAction("SignIn", "Login");

        var messages = await _messageService.GetInboxAsync(currentUser.Email, q, categoryId);

        ViewBag.CurrentFilter = string.IsNullOrWhiteSpace(filter) ? "all" : filter;
        ViewBag.CurrentCategoryId = categoryId;
        return View(messages);
    }

    public async Task<IActionResult> Sendbox(string? q, string? filter)
    {
        var currentUser = await _userManager.GetUserAsync(User);

        if (currentUser is null)
            return RedirectToAction("SignIn", "Login");

        var messages = await _messageService.GetSentMessagesAsync(currentUser.Email, q);

        ViewBag.CurrentFilter = string.IsNullOrWhiteSpace(filter) ? "all" : filter;
        return View(messages);
    }

    public async Task<IActionResult> Draftbox(string? q, string? filter)
    {
        var currentUser = await _userManager.GetUserAsync(User);

        if (currentUser is null)
            return RedirectToAction("SignIn", "Login");

        var drafts = await _messageService.GetDraftsAsync(currentUser.Email, q);

        ViewBag.CurrentFilter = string.IsNullOrWhiteSpace(filter) ? "all" : filter;
        return View(drafts);
    }

    [HttpGet]
    public async Task<IActionResult> Trashbox(string? q, string? filter)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
            return RedirectToAction("SignIn", "Login");

        var trashItems = await _messageService.GetTrashAsync(currentUser.Email, q);

        ViewBag.CurrentFilter = string.IsNullOrWhiteSpace(filter) ? "all" : filter;
        return View(trashItems);
    }

    [HttpGet]
    public async Task<IActionResult> Starredbox(string? q, string? filter)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser is null)
            return RedirectToAction("SignIn", "Login");

        var starredMessages = await _messageService.GetStarredAsync(currentUser.Email!, q);

        ViewBag.CurrentFilter = string.IsNullOrWhiteSpace(filter) ? "all" : filter;
        return View(starredMessages);
    }

    public async Task<IActionResult> CreateMessage(int? id)
    {
        if (id.HasValue)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var draft = await _messageService.GetDraftDetailAsync(id.Value, currentUser.Email);

            if (draft is null)
            {
                this.SetToastMessage("Taslak İçeriği Bulunamadı.", ToastType.Error);
                return RedirectToAction("Page403", "ErrorPages");
            }

            return View(draft);
        }

        return View(new CreateMessageViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> CreateMessage(CreateMessageViewModel model, string action)
    {

        var currentUser = await _userManager.GetUserAsync(User);

        if (currentUser is null)
            return RedirectToAction("SignIn", "Login");

        if (action == "draft")
        {
            var draftId = await _messageService.SaveDraftAsync(
                model.DraftId,
                currentUser.Email,
                model.ReceiverEmail,
                model.Subject,
                model.MessageDetail);

            this.SetToastMessage("Taslak kaydedildi.", ToastType.Info);
            return RedirectToAction("CreateMessage", new { id = draftId });
        }

        if (!ModelState.IsValid)
            return View(model);

        if (string.Equals(model.ReceiverEmail, currentUser.Email, StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(nameof(model.ReceiverEmail), "Kendinize mesaj gönderemezsiniz.");
            return View(model);
        }

        var sent = await _messageService.SendMessageAsync(
            currentUser.Email,
            model.ReceiverEmail,
            model.Subject,
            model.MessageDetail);

        if (!sent)
        {
            ModelState.AddModelError(nameof(model.ReceiverEmail), "Bu e-posta adresine sahip kayıtlı kullanıcı bulunamadı.");
            return View(model);
        }

        this.SetToastMessage("Mesaj gönderme işlemi başarılı.", ToastType.Success);

        return RedirectToAction("Sendbox");
    }

    [HttpGet("Message/{box:regex(^(Inbox|Sendbox|Trashbox|Starredbox)$)}/MessageDetail/{id:int}", Name = "MessageDetailByBox")]
    public async Task<IActionResult> MessageDetail(string box, int id)
    {
        var currentUser = await _userManager.GetUserAsync(User);

        MessageDetailViewModel? detail;
        if (string.Equals(box, "Inbox", StringComparison.OrdinalIgnoreCase))
            detail = await _messageService.GetMessageDetailAsync(id, currentUser.Email);
        else if (string.Equals(box, "Sendbox", StringComparison.OrdinalIgnoreCase))
            detail = await _messageService.GetSentMessageDetailAsync(id, currentUser.Email);
        else if (string.Equals(box, "Starredbox", StringComparison.OrdinalIgnoreCase))
            detail = await _messageService.GetMessageDetailAsync(id, currentUser.Email)
                     ?? await _messageService.GetSentMessageDetailAsync(id, currentUser.Email);
        else
            detail = await _messageService.GetTrashDetailAsync(id, currentUser.Email);

        if (detail == null)
        {
            return RedirectToAction("Page403", "ErrorPages");
        }

        ViewBag.SourceBox = box;
        return View(detail);
    }

    [HttpPost]
    public async Task<IActionResult> MarkRead(int id)
    {
        var currentUser = await _userManager.GetUserAsync(User);

        if (currentUser is null)
            return RedirectToAction("SignIn", "Login");

        var detail = await _messageService.GetMessageDetailAsync(id, currentUser.Email);

        if (detail is null)
            return RedirectToAction("Page403", "ErrorPages");

        await _messageService.MarkAsReadAsync(id);
        this.SetToastMessage("Mesaj okundu olarak işaretlendi.", ToastType.Info);

        return RedirectToRoute("MessageDetailByBox", new { box = "Inbox", id });
    }

    [HttpPost]
    public async Task<IActionResult> MarkUnRead(int id)
    {
        var currentUser = await _userManager.GetUserAsync(User);

        if (currentUser is null)
            return RedirectToAction("SignIn", "Login");

        var detail = await _messageService.GetMessageDetailAsync(id, currentUser.Email);

        if (detail == null)
        {
            return RedirectToAction("Page403", "ErrorPages");
        }

        await _messageService.MarkAsUnreadAsync(id);
        this.SetToastMessage("Mesaj okunmadı olarak işaretlendi.", ToastType.Info);

        return RedirectToRoute("MessageDetailByBox", new { box = "Inbox", id });
    }

    [HttpPost]
    public async Task<IActionResult> Reply(ReplyMessageViewModel model)
    {
        if (!ModelState.IsValid)
            return RedirectToRoute("MessageDetailByBox", new { box = "Inbox", id = model.OriginalMessageId });

        var currentUser = await _userManager.GetUserAsync(User);

        if (currentUser is null)
            return RedirectToAction("SignIn", "Login");

        var detail = await _messageService.GetMessageDetailAsync(model.OriginalMessageId, currentUser.Email);
        if (detail is null)
            return RedirectToAction("Page403", "ErrorPages");

        await _messageService.ReplyAsync(model.OriginalMessageId, currentUser.Email, model.Body);
        this.SetToastMessage("Yanıtınız gönderildi.", ToastType.Success);

        return RedirectToRoute("MessageDetailByBox", new { box = "Inbox", id = model.OriginalMessageId });
    }

    [HttpPost]
    public async Task<IActionResult> Forward(ForwardMessageViewModel model)
    {
        if (!ModelState.IsValid)
            return RedirectToRoute("MessageDetailByBox", new { box = "Inbox", id = model.OriginalMessageId });

        var currentUser = await _userManager.GetUserAsync(User);

        if (currentUser is null)
            return RedirectToAction("SignIn", "Login");

        var detail = await _messageService.GetMessageDetailAsync(model.OriginalMessageId, currentUser.Email);
        if (detail == null)
        {
            return RedirectToAction("Page403", "ErrorPages");
        }


        if (string.Equals(model.To, currentUser.Email, StringComparison.OrdinalIgnoreCase))
        {
            this.SetToastMessage("Kendinize mesaj iletemezsiniz.", ToastType.Error);
            return RedirectToRoute("MessageDetailByBox", new { box = "Inbox", id = model.OriginalMessageId });
        }

        await _messageService.ForwardAsync(model.OriginalMessageId, currentUser.Email, model.To, model.Note);
        this.SetToastMessage($"{model.To} adresine iletildi.", ToastType.Success);

        return RedirectToRoute("MessageDetailByBox", new { box = "Inbox", id = model.OriginalMessageId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDrafts(List<int> ids)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        var deletedCount = await _messageService.DeleteDraftsAsync(ids, currentUser.Email);

        if (deletedCount == 0)
            this.SetToastMessage("Silinecek taslak bulunamadı.", ToastType.Error);
        else
            this.SetToastMessage($"{deletedCount} taslak silindi.", ToastType.Success);

        return RedirectToAction("Draftbox");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteInboxMessages(List<int> ids)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser is null)
            return RedirectToAction("SignIn", "Login");

        if (ids is null || ids.Count == 0)
            return RedirectToAction("Inbox");

        var deletedCount = await _messageService.DeleteInboxMessagesAsync(ids, currentUser.Email!);

        if (deletedCount > 0)
            this.SetToastMessage($"{deletedCount} mesaj çöp kutusuna taşındı.", ToastType.Info);

        return RedirectToAction("Inbox");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSentMessages(List<int> ids)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser is null)
            return RedirectToAction("SignIn", "Login");

        if (ids is null || ids.Count == 0)
            return RedirectToAction("Sendbox");

        var deletedCount = await _messageService.DeleteSentMessagesAsync(ids, currentUser.Email!);

        if (deletedCount > 0)
            this.SetToastMessage($"{deletedCount} mesaj çöp kutusuna taşındı.", ToastType.Info);

        return RedirectToAction("Sendbox");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PermanentlyDelete(List<int> ids)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser is null)
            return RedirectToAction("SignIn", "Login");

        if (ids is null || ids.Count == 0)
            return RedirectToAction("Trashbox");

        var deletedCount = await _messageService.PermanentlyDeleteAsync(ids, currentUser.Email!);

        if (deletedCount > 0)
            this.SetToastMessage($"{deletedCount} öğe kalıcı olarak silindi.", ToastType.Success);

        return RedirectToAction("Trashbox");
    }

    public async Task<IActionResult> RestoreMessages(List<int> ids)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser is null)
            return RedirectToAction("SignIn", "Login");

        if (ids is null || ids.Count == 0)
            return RedirectToAction("Trashbox");

        var restoredCount = await _messageService.RestoreAsync(ids, currentUser.Email!);

        if (restoredCount > 0)
            this.SetToastMessage($"{restoredCount} mesaj geri yüklendi.", ToastType.Success);
        else
            this.SetToastMessage("Geri yüklenecek mesaj bulunamadı.", ToastType.Error);

        return RedirectToAction("Trashbox");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UnstarMessages(List<int> ids)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser is null)
            return RedirectToAction("SignIn", "Login");

        if (ids is null || ids.Count == 0)
            return RedirectToAction("Starredbox");

        var unstarredCount = await _messageService.UnstarMessagesAsync(ids, currentUser.Email!);

        if (unstarredCount > 0)
            this.SetToastMessage($"{unstarredCount} mesaj yıldızlılardan çıkarıldı.", ToastType.Info);

        return RedirectToAction("Starredbox");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStar(int id)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser is null)
            return Unauthorized();

        var isStarred = await _messageService.ToggleStarAsync(id, currentUser.Email!);
        return Json(new { isStarred });
    }

}