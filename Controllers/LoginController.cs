using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_IdentityEmailProject.Entities;
using MYAcademy_IdentityEmailProject.ViewModels;

namespace MYAcademy_IdentityEmailProject.Controllers;


[AllowAnonymous]
public class LoginController : Controller
{
    private readonly SignInManager<AppUser> _signInManager;
    private readonly UserManager<AppUser> _userManager;

    public LoginController(SignInManager<AppUser> signInManager, UserManager<AppUser> userManager)
    {
        _signInManager = signInManager;
        _userManager = userManager;
    }

    public IActionResult SignIn()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> SignIn(UserLoginViewModel userLoginViewModel)
    {
        if (!ModelState.IsValid)
            return View(userLoginViewModel);

        var user = await _userManager.FindByEmailAsync(userLoginViewModel.Email);
        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı.");
            return View(userLoginViewModel);
        }

        var result = await _signInManager.PasswordSignInAsync(
            user.UserName!,
            userLoginViewModel.Password,
            userLoginViewModel.RememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded)
        {
            return RedirectToAction("Inbox", "Inbox");
        }

        if (result.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty, "Çok fazla başarısız deneme nedeniyle hesabınız geçici olarak kilitlendi. Lütfen birkaç dakika sonra tekrar deneyin.");
            return View(userLoginViewModel);
        }

        if (result.IsNotAllowed)
        {
            ModelState.AddModelError(string.Empty, "Hesabınız henüz doğrulanmamış. Lütfen e-posta adresinize gönderilen kodu girin.");
            return View(userLoginViewModel);
        }

        ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı.");
        return View(userLoginViewModel);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> SignOut()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("SignIn", "Login");
    }
}