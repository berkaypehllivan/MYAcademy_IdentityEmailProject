using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using MYAcademy_IdentityEmailProject.Entities;
using MYAcademy_IdentityEmailProject.Extensions;
using MYAcademy_IdentityEmailProject.Helpers;
using MYAcademy_IdentityEmailProject.Services.Abstract;
using MYAcademy_IdentityEmailProject.ViewModels;
using System.Text;

namespace MYAcademy_IdentityEmailProject.Controllers;

public class LoginController : Controller
{
    private readonly SignInManager<AppUser> _signInManager;
    private readonly UserManager<AppUser> _userManager;
    private readonly IEmailService _emailService;

    public LoginController(SignInManager<AppUser> signInManager, UserManager<AppUser> userManager, IEmailService emailService)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _emailService = emailService;
    }

    [AllowAnonymous]
    public IActionResult SignIn()
    {
        return View();
    }

    [AllowAnonymous]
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

    [AllowAnonymous]
    [HttpGet]
    public IActionResult ForgotPassword()
    {
        return View();
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var appUser = await _userManager.FindByEmailAsync(model.Email);
        if (appUser is not null)
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(appUser);
            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            var resetUrl = Url.Action(
                "ResetPassword",
                "Login",
                new { Email = appUser.Email, token = encodedToken },
                Request.Scheme);

            if (resetUrl is not null)
            {
                var emailBody = EmailTemplates.ResetPassword($"{appUser.Name} {appUser.Surname}", resetUrl);

                await _emailService.SendEmailAsync(
                appUser.Email!,
                $"{appUser.Name} {appUser.Surname}",
                "Şifre Sıfırlama Talebi",
                emailBody);
            }
        }
        ViewBag.IsSent = true;
        return View(model);
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult ResetPassword(string email, string token)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token))
            return RedirectToAction("SignIn");

        var model = new ResetPasswordViewModel
        {
            Email = email,
            Token = token
        };

        return View(model);
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var appUser = await _userManager.FindByEmailAsync(model.Email);
        if (appUser is null)
        {
            ModelState.AddModelError(string.Empty, "Geçersiz veya süresi dolmuş şifre sıfırlama bağlantısı.");
            return View(model);
        }

        string decodedToken;

        try
        {
            decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(model.Token));
        }
        catch
        {
            ModelState.AddModelError(string.Empty, "Geçersiz sıfırlama anahtarı.");
            return View(model);
        }

        var result = await _userManager.ResetPasswordAsync(appUser, decodedToken, model.NewPassword);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(model);
        }

        this.SetToastMessage("Şifreniz başarıyla güncellendi. Yeni şifrenizle giriş yapabilirsiniz.", ToastType.Success);
        return RedirectToAction("SignIn");
    }
}