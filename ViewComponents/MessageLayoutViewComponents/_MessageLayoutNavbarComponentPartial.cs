using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_IdentityEmailProject.Entities;
using MYAcademy_IdentityEmailProject.Services.Abstract;
using MYAcademy_IdentityEmailProject.ViewModels;

namespace MYAcademy_IdentityEmailProject.ViewComponents.MessageLayoutViewComponents;

public class _MessageLayoutNavbarComponentPartial : ViewComponent
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IInboxService _inboxService;

    public _MessageLayoutNavbarComponentPartial(UserManager<AppUser> userManager, IInboxService inboxService)
    {
        _userManager = userManager;
        _inboxService = inboxService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var user = await _userManager.GetUserAsync(HttpContext.User);
        var fullName = user is not null
            ? $"{user.Name} {user.Surname}".Trim()
            : string.Empty;

        var notifications = user is not null
            ? await _inboxService.GetNavbarNotificationsAsync(user.Email!)
            : new NavbarNotificationViewModel();

        var model = new NavbarViewModel
        {
            FullName = string.IsNullOrWhiteSpace(fullName) ? "Kullanıcı" : fullName,
            Email = user?.Email ?? string.Empty,
            ImageUrl = user?.ImageUrl,
            Notifications = notifications
        };

        return View(model);
    }
}
