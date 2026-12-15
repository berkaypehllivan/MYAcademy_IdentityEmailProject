using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace MYAcademy_IdentityEmailProject.Controllers;

[AllowAnonymous]
public class ErrorPagesController : Controller
{
    public IActionResult Page401()
    {
        var feature = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();
        if (feature is null)
            return Redirect("~/");

        ViewData["ReturnUrl"] = feature.OriginalPath;
        return View();
    }

    public IActionResult Page403()
    {
        if (HttpContext.Features.Get<IStatusCodeReExecuteFeature>() is null)
            return Redirect("~/");

        return View();
    }

    public IActionResult Page404()
    {
        if (HttpContext.Features.Get<IStatusCodeReExecuteFeature>() is null)
            return Redirect("~/");

        return View();
    }

    public IActionResult Page500()
    {
        if (HttpContext.Features.Get<IExceptionHandlerPathFeature>() is null)
            return Redirect("~/");

        return View();
    }
}