using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Helpers.Extensions;

/// <summary>
/// Shared POST/Redirect/Get helpers for Admin actions backed by <see cref="OperationResult"/>.
/// </summary>
public static class ControllerResultExtensions
{
    public static async Task<IActionResult> SaveAsync<TModel>(
        this Controller controller,
        TModel model,
        Func<Task<OperationResult>> save,
        string successMessage,
        Func<Task>? reload = null,
        string redirectAction = "Index")
    {
        if (!controller.ModelState.IsValid)
        {
            if (reload != null)
            {
                await reload();
            }

            return controller.View(model);
        }

        var result = await save();
        if (result.IsNotFound)
        {
            return controller.NotFound();
        }

        if (!result.Succeeded)
        {
            controller.ModelState.AddModelError(string.Empty, result.ErrorMessage);
            if (reload != null)
            {
                await reload();
            }

            return controller.View(model);
        }

        controller.FlashSuccess(successMessage);
        return controller.RedirectToAction(redirectAction);
    }

    /// <summary>
    /// Save for a form shown in a modal: on success returns JSON so the page can reload,
    /// on a validation or business error returns the form partial (400) with the errors.
    /// </summary>
    public static async Task<IActionResult> SaveInModalAsync<TModel>(
        this Controller controller,
        TModel model,
        Func<Task<OperationResult>> save,
        string successMessage,
        string formPartialName)
    {
        if (controller.ModelState.IsValid)
        {
            var result = await save();
            if (result.IsNotFound)
            {
                return controller.NotFound();
            }

            if (result.Succeeded)
            {
                controller.FlashSuccess(successMessage);
                return controller.Json(new { success = true });
            }

            controller.ModelState.AddModelError(string.Empty, result.ErrorMessage);
        }

        controller.Response.StatusCode = StatusCodes.Status400BadRequest;
        return controller.PartialView(formPartialName, model);
    }

    public static async Task<IActionResult> DeleteAsync(
        this Controller controller,
        Func<Task<OperationResult>> delete,
        string successMessage,
        string redirectAction = "Index")
    {
        var result = await delete();
        if (result.Succeeded)
        {
            controller.FlashSuccess(successMessage);
        }
        else
        {
            controller.FlashError(result.ErrorMessage);
        }

        return controller.RedirectToAction(redirectAction);
    }
}
