namespace ElearningMvc.Helpers.Extensions;

public static class StringExtensions
{
    public static string ImageOrDefault(this string? url, string fallback) =>
        string.IsNullOrEmpty(url) ? fallback : url;
}
