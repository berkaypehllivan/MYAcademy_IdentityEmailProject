using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_IdentityEmailProject.Entities;

namespace MYAcademy_IdentityEmailProject.Controllers;

public abstract class BaseMessageController : Controller
{
    protected readonly UserManager<AppUser> _userManager;

    protected BaseMessageController(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }

    protected async Task<AppUser?> GetCurrentUserAsync()
    {
        return await _userManager.GetUserAsync(User);
    }
}
