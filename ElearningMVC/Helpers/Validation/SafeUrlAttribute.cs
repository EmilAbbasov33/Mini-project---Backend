using System.ComponentModel.DataAnnotations;

namespace ElearningMvc.Helpers.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
public sealed class SafeUrlAttribute : ValidationAttribute
{
    public SafeUrlAttribute() : base("Link '/' və ya 'https://' ilə başlamalıdır.") { }

    /// <summary>Empty, "#", a local path ("/x", but not "//" or "/\\") or an absolute http(s) URL.</summary>
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext) =>
        value is not string url || IsSafe(url.Trim())
            ? ValidationResult.Success
            : new ValidationResult(ErrorMessageString);

    private static bool IsSafe(string url) =>
        url is "" or "#" ||
        (url.StartsWith('/') && !url.StartsWith("//", StringComparison.Ordinal) && !url.StartsWith("/\\", StringComparison.Ordinal)) ||
        (Uri.TryCreate(url, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps));
}
