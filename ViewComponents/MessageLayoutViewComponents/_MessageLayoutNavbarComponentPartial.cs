using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_IdentityEmailProject.Entities;
using MYAcademy_IdentityEmailProject.ViewModels;

namespace MYAcademy_IdentityEmailProject.ViewComponents.MessageLayoutViewComponents;

public class _MessageLayoutNavbarComponentPartial : ViewComponent
{
    private readonly UserManager<AppUser> _userManager;

    public _MessageLayoutNavbarComponentPartial(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var user = await _userManager.GetUserAsync(HttpContext.User);

        var model = new NavbarViewModel
        {
            FullName = user != null ? $"{user.Name} {user.Surname}" : "Bilinmeyen Kullanıcı",
            Email = user?.Email ?? ""
        };

        return View(model);
    }
}
