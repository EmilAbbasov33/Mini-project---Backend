namespace ElearningMvc.Helpers.Extensions;

public static class StringExtensions
{
    public static string ImageOrDefault(this string? url, string fallback) =>
        string.IsNullOrEmpty(url) ? fallback : url;

    /// <summary>Trimmed text, or <c>null</c> when it is empty or whitespace.</summary>
    public static string? TrimToNull(this string? text) =>
        string.IsNullOrWhiteSpace(text) ? null : text.Trim();
}
