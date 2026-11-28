namespace ElearningMvc.Helpers.Extensions;

public static class HttpRequestExtensions
{
    /// <summary>True when the request was sent by admin.js (fetch with the X-Requested-With header).</summary>
    public static bool IsAjaxRequest(this HttpRequest request) =>
        request.Headers.XRequestedWith == "XMLHttpRequest";
}
