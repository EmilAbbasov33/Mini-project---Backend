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
            controller.ModelState.AddModelError(string.Empty, result.Error ?? string.Empty);
            if (reload != null)
            {
                await reload();
            }

            return controller.View(model);
        }

        controller.FlashSuccess(successMessage);
        return controller.RedirectToAction(redirectAction);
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
            controller.FlashError(result.Error ?? string.Empty);
        }

        return controller.RedirectToAction(redirectAction);
    }
}
