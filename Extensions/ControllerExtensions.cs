using Microsoft.AspNetCore.Mvc;

namespace MYAcademy_IdentityEmailProject.Extensions;

public static class ControllerExtensions
{
    public static void SetToastMessage(this Controller controller, string message, ToastType type = ToastType.Info)
    {
        controller.TempData["ToastMessage"] = message;
        controller.TempData["ToastType"] = type.ToString().ToLowerInvariant();
    }
}
