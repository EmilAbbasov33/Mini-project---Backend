
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options => options.UseAzerbaijaniBindingMessages());
builder.Services
    .AddDatabase(builder.Configuration)
    .AddIdentityAndCookies()
    .AddPermissionAuthorization()
    .AddRequestLimits(builder.Configuration)
    .AddApplicationServices();

var app = builder.Build();

await app.InitializeDatabaseAsync();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Home/Status", "?code={0}");
app.UseSecurityHeaders();
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapHealthChecks("/health");

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
