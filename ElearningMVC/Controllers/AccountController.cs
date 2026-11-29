using System.Security.Claims;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ElearningMvc.Controllers;

public class AccountController(IAccountService accountService) : Controller
{
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        // Where to go after login: an explicit returnUrl, else the remembered page, else the page the visitor came from.
        var target = Url.IsLocalUrl(returnUrl) ? returnUrl : ReturnUrlStore.Take(HttpContext) ?? ReturnUrlStore.FromReferer(HttpContext);
        return View(new LoginVM { ReturnUrl = target });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting(ServiceCollectionExtensions.AuthRateLimitPolicy)]
    public async Task<IActionResult> Login(LoginVM model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await accountService.LoginAsync(model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage);
            return View(model);
        }

        // Only follow local return URLs, so the login page cannot be used as an open redirect.
        return Url.IsLocalUrl(model.ReturnUrl)
            ? Redirect(model.ReturnUrl)
            : RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(new RegisterVM());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting(ServiceCollectionExtensions.AuthRateLimitPolicy)]
    public async Task<IActionResult> Register(RegisterVM model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var (succeeded, errors) = await accountService.RegisterAsync(model);

        if (succeeded)
        {
            this.FlashSuccess("Qeydiyyatınız uğurla tamamlandı! Xoş gəlmisiniz.");
            return RedirectToAction("Index", "Home");
        }

        foreach (var error in errors)
        {
            ModelState.AddModelError(string.Empty, error);
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await accountService.LogoutAsync();
        this.FlashSuccess("Hesabınızdan uğurla çıxış edildi.");
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Profile()
    {
        var profile = await accountService.GetProfileAsync(CurrentUserId);
        return profile == null ? NotFound() : View(profile);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Profile(ProfileVM model)
    {
        var current = await accountService.GetProfileAsync(CurrentUserId);
        if (current == null)
        {
            return NotFound();
        }

        // Read-only values always come from the account, not from the posted form.
        model.Email = current.Email;
        model.ExistingImageUrl = current.ExistingImageUrl;
        model.Courses = current.Courses;
        model.Requests = current.Requests;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await accountService.UpdateProfileAsync(CurrentUserId, model);
        if (result.IsNotFound)
        {
            return NotFound();
        }

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage);
            return View(model);
        }

        this.FlashSuccess("Profiliniz uğurla yeniləndi.");
        return RedirectToAction(nameof(Profile));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    [EnableRateLimiting(ServiceCollectionExtensions.AuthRateLimitPolicy)]
    public async Task<IActionResult> ChangePassword(ChangePasswordVM model)
    {
        var current = await accountService.GetProfileAsync(CurrentUserId);
        if (current == null)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var result = await accountService.ChangePasswordAsync(CurrentUserId, model);
            if (result.IsNotFound)
            {
                return NotFound();
            }

            if (result.Succeeded)
            {
                this.FlashSuccess("Şifrəniz uğurla dəyişdirildi.");
                return RedirectToAction(nameof(Profile));
            }

            ModelState.AddModelError(PasswordErrorKey, result.ErrorMessage);
        }

        // Show the profile again with the password panel open and the errors inside it.
        ViewData["PasswordOpen"] = true;
        return View(nameof(Profile), current);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> SendRequest(SupportRequestVM model)
    {
        var current = await accountService.GetProfileAsync(CurrentUserId);
        if (current == null)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var result = await accountService.SendRequestAsync(CurrentUserId, model);
            if (result.IsNotFound)
            {
                return NotFound();
            }

            if (result.Succeeded)
            {
                this.FlashSuccess("Müraciətiniz göndərildi. Admin ən qısa zamanda baxacaq.");
                return RedirectToAction(nameof(Profile), controllerName: null, fragment: "requests");
            }

            ModelState.AddModelError(RequestErrorKey, result.ErrorMessage);
        }

        // Show the profile again with the request panel open, keeping what the user typed.
        ViewData["RequestOpen"] = true;
        ViewData["SupportRequest"] = model;
        return View(nameof(Profile), current);
    }

    private const string PasswordErrorKey = "ChangePassword";
    private const string RequestErrorKey = "SupportRequest";

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new InvalidOperationException("The signed-in user has no identifier claim.");

    [HttpGet]
    public IActionResult AccessDenied()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View();
    }
}
