using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Helpers.Extensions;

/// <summary>
/// One-time ("flash") messages shown after a redirect by Views/Shared/_AlertsPartial.cshtml.
/// </summary>
public static class FlashMessageExtensions
{
    public const string SuccessKey = "Success";
    public const string ErrorKey = "Error";

    public static void FlashSuccess(this Controller controller, string message) => controller.TempData[SuccessKey] = message;

    public static void FlashError(this Controller controller, string message) => controller.TempData[ErrorKey] = message;
}
