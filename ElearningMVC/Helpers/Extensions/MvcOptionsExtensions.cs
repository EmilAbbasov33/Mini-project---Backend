using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Helpers.Extensions;

public static class MvcOptionsExtensions
{
    /// <summary>
    /// Replaces ASP.NET Core's built-in English model binding messages (e.g. "The value '' is invalid.")
    /// with Azerbaijani ones, so every form error is in the same language.
    /// </summary>
    public static MvcOptions UseAzerbaijaniBindingMessages(this MvcOptions options)
    {
        var messages = options.ModelBindingMessageProvider;
        messages.SetValueMustNotBeNullAccessor(_ => "Bu sahə mütləqdir.");
        messages.SetMissingBindRequiredValueAccessor(_ => "Bu sahə mütləqdir.");
        messages.SetMissingKeyOrValueAccessor(() => "Bu sahə mütləqdir.");
        messages.SetAttemptedValueIsInvalidAccessor((value, _) => $"'{value}' düzgün dəyər deyil.");
        messages.SetNonPropertyAttemptedValueIsInvalidAccessor(value => $"'{value}' düzgün dəyər deyil.");
        messages.SetUnknownValueIsInvalidAccessor(_ => "Daxil edilən dəyər düzgün deyil.");
        messages.SetNonPropertyUnknownValueIsInvalidAccessor(() => "Daxil edilən dəyər düzgün deyil.");
        messages.SetValueIsInvalidAccessor(value => $"'{value}' düzgün dəyər deyil.");
        messages.SetValueMustBeANumberAccessor(_ => "Bu sahəyə rəqəm daxil edin.");
        messages.SetNonPropertyValueMustBeANumberAccessor(() => "Rəqəm daxil edin.");
        messages.SetMissingRequestBodyRequiredValueAccessor(() => "Sorğu boşdur.");
        return options;
    }
}
