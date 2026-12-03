using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_IdentityEmailProject.Entities;
using MYAcademy_IdentityEmailProject.Extensions;
using MYAcademy_IdentityEmailProject.Services.Abstract;
using MYAcademy_IdentityEmailProject.ViewModels;

namespace MYAcademy_IdentityEmailProject.Controllers;

public class DraftboxController : BaseMessageController
{
    private readonly IDraftboxService _draftboxService;
    private readonly IMessageActionsService _messageActionsService;
    public DraftboxController(UserManager<AppUser> userManager, IDraftboxService draftboxService, IMessageActionsService messageActionsService) : base(userManager)
    {
        _draftboxService = draftboxService;
        _messageActionsService = messageActionsService;
    }

    [HttpGet]
    public async Task<IActionResult> Draftbox(string? q, string? filter)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null)
            return RedirectToAction("SignIn", "Login");

        var drafts = await _draftboxService.GetDraftsAsync(currentUser.Email!, q);

        ViewBag.CurrentFilter = string.IsNullOrWhiteSpace(filter) ? "all" : filter;
        return View(drafts);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDrafts(List<Guid> ids)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null)
            return RedirectToAction("SignIn", "Login");

        var deletedCount = await _draftboxService.DeleteDraftsAsync(ids, currentUser.Email!);

        if (deletedCount == 0)
            this.SetToastMessage("Silinecek taslak bulunamadı.", ToastType.Error);
        else
            this.SetToastMessage($"{deletedCount} taslak silindi.", ToastType.Success);

        return RedirectToAction("Draftbox");
    }

    [HttpGet]
    public async Task<IActionResult> CreateMessage(Guid? id)
    {
        if (id.HasValue)
        {
            var currentUser = await GetCurrentUserAsync();
            if (currentUser is null)
                return RedirectToAction("SignIn", "Login");

            var draft = await _draftboxService.GetDraftDetailAsync(id.Value, currentUser.Email!);

            if (draft is null)
            {
                this.SetToastMessage("Taslak içeriği bulunamadı.", ToastType.Error);
                return RedirectToAction("Page403", "ErrorPages");
            }

            return View(draft);
        }
        return View(new CreateMessageViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> CreateMessage(CreateMessageViewModel model, string action)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null)
            return RedirectToAction("SignIn", "Login");

        if (action == "draft")
        {
            if (!string.IsNullOrWhiteSpace(model.ReceiverEmail))
            {
                var receiverExists = await _userManager.FindByEmailAsync(model.ReceiverEmail) is not null;
                if (!receiverExists)
                {
                    ModelState.AddModelError(nameof(model.ReceiverEmail), "Bu e-posta adresine sahip bir kullanıcı bulunamadı.");
                    return View(model);
                }
            }

            Guid draftId;
            try
            {
                draftId = await _draftboxService.SaveDraftAsync(
                    model.DraftId,
                    currentUser.Email!,
                    model.ReceiverEmail,
                    model.Subject,
                    model.MessageDetail);
            }
            catch (InvalidOperationException)
            {
                this.SetToastMessage("Taslak bulunamadı.", ToastType.Error);
                return RedirectToAction("Page403", "ErrorPages");
            }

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

        var sent = model.DraftId.HasValue
            ? await _draftboxService.SendDraftAsync(model.DraftId.Value, currentUser.Email!, model.ReceiverEmail, model.Subject, model.MessageDetail)
            : await _messageActionsService.SendMessageAsync(currentUser.Email!, model.ReceiverEmail, model.Subject, model.MessageDetail);

        if (!sent)
        {
            ModelState.AddModelError(nameof(model.ReceiverEmail), "Bu e-posta adresine sahip kayıtlı kullanıcı bulunamadı.");
            return View(model);
        }

        this.SetToastMessage("Mesaj gönderme işlemi başarılı.", ToastType.Success);

        return RedirectToAction("Sendbox", "Sendbox");
    }
}
