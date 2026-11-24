using ElearningMvc.Data;

namespace ElearningMvc.Helpers.Extensions;

public static class WebApplicationExtensions
{
    /// <summary>
    /// Applies migrations and seeds reference data unless <c>Database:InitializeOnStartup</c> is false.
    /// Fails fast: running against a database that failed to migrate only produces confusing errors later.
    /// </summary>
    public static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        if (!app.Configuration.GetValue("Database:InitializeOnStartup", true))
            return;

        try
        {
            await DbSeeder.MigrateAndSeedAsync(app.Services);
        }
        catch (Exception ex)
        {
            app.Logger.LogCritical(ex, "Verilənlər bazasının miqrasiyası və seed prosesində xəta baş verdi.");
            throw;
        }
    }

    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app) =>
        app.Use(async (context, next) =>
        {
            var headers = context.Response.Headers;
            headers.XContentTypeOptions = "nosniff";
            headers.XFrameOptions = "DENY";
            headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
            await next();
        });
}
