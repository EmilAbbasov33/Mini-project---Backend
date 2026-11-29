namespace ElearningMvc.Helpers.Security;

/// <summary>
/// Remembers where to send the user after login in a short-lived cookie, so the login page address stays
/// a clean <c>/Account/Login</c> instead of carrying an escaped <c>?ReturnUrl=%2F...</c>.
/// </summary>
public static class ReturnUrlStore
{
    private const string CookieName = "elmvc.returnurl";
    private const int MaxLength = 2000;

    public static void Remember(HttpContext context, string? localUrl)
    {
        if (!IsLocal(localUrl))
        {
            return;
        }

        context.Response.Cookies.Append(CookieName, localUrl!, new CookieOptions
        {
            HttpOnly = true,
            Secure = context.Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            MaxAge = TimeSpan.FromMinutes(15),
            IsEssential = true
        });
    }

    /// <summary>Reads and clears the remembered address; null when there is none or it is not a local path.</summary>
    public static string? Take(HttpContext context)
    {
        var value = context.Request.Cookies[CookieName];
        if (value == null)
        {
            return null;
        }

        context.Response.Cookies.Delete(CookieName);
        return IsLocal(value) ? value : null;
    }

    /// <summary>The page the visitor came from, when it is on this site and is not an account page.</summary>
    public static string? FromReferer(HttpContext context)
    {
        if (!Uri.TryCreate(context.Request.Headers.Referer.ToString(), UriKind.Absolute, out var referer)
            || !string.Equals(referer.Authority, context.Request.Host.Value, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var path = referer.PathAndQuery;
        return path.StartsWith("/Account/", StringComparison.OrdinalIgnoreCase) || !IsLocal(path) ? null : path;
    }

    // Same rule as Url.IsLocalUrl: a path on this site, never "//host" or "/\host".
    private static bool IsLocal(string? url) =>
        !string.IsNullOrEmpty(url)
        && url.Length <= MaxLength
        && url[0] == '/'
        && (url.Length == 1 || (url[1] != '/' && url[1] != '\\'));
}