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

    public async Task<IActionResult> Inbox(string? q)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        var messages = await _messageService.GetInboxAsync(currentUser.Email, q);
        return View(messages);
    }

    public async Task<IActionResult> Sendbox(string? q)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        var messages = await _messageService.GetSentMessagesAsync(currentUser.Email, q);
        return View(messages);
    }

    public async Task<IActionResult> Draftbox(string? q)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        var drafts = await _messageService.GetDraftsAsync(currentUser.Email, q);
        return View(drafts);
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

    [HttpGet("Message/{box:regex(^(Inbox|Sendbox)$)}/MessageDetail/{id:int}", Name = "MessageDetailByBox")]
    public async Task<IActionResult> MessageDetail(string box, int id)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        var detail = string.Equals(box, "Inbox", StringComparison.OrdinalIgnoreCase)
                ? await _messageService.GetMessageDetailAsync(id, currentUser.Email)
                : await _messageService.GetSentMessageDetailAsync(id, currentUser.Email);

        if (detail == null)
        {
            return RedirectToAction("Page403", "ErrorPages");
        }

        return View(detail);

    }

    [HttpPost]
    public async Task<IActionResult> MarkRead(int id)
    {
        var currentUser = await _userManager.GetUserAsync(User);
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

    public async Task<IActionResult> DeleteDraft(int id)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        var deleted = await _messageService.DeleteDraftAsync(id, currentUser.Email);

        if (!deleted)
            return RedirectToAction("Page403", "ErrorPages");

        this.SetToastMessage("Taslak silindi.", ToastType.Info);
        return RedirectToAction("Draftbox");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AutoSaveDraft(CreateMessageViewModel model)
    {
        var currentUser = await _userManager.GetUserAsync(User);

        bool isEmpty = string.IsNullOrWhiteSpace(model.ReceiverEmail)
            && string.IsNullOrWhiteSpace(model.Subject)
            && string.IsNullOrWhiteSpace(model.MessageDetail);

        if (isEmpty)
            return Json(new { saved = false });

        var draftId = await _messageService.SaveDraftAsync(
            model.DraftId, currentUser.Email, model.ReceiverEmail, model.Subject, model.MessageDetail);

         
        //this.SetToastMessage("Taslak otomatik olarak kaydedildi.", ToastType.Info); TODO

        return Json(new { saved = true, draftId });
    }
}