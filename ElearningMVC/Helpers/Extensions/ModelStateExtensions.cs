using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ElearningMvc.Helpers.Extensions;

public static class ModelStateExtensions
{
    public static string AllErrors(this ModelStateDictionary modelState) =>
        string.Join(" ", modelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
}
