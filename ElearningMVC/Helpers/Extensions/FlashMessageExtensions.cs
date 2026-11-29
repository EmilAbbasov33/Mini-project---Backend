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

    /// <summary>Shows <paramref name="successMessage"/> when the operation succeeded, otherwise its error.</summary>
    public static void Flash(this Controller controller, OperationResult result, string successMessage)
    {
        if (result.Succeeded)
            controller.FlashSuccess(successMessage);
        else
            controller.FlashError(result.ErrorMessage);
    }
}
