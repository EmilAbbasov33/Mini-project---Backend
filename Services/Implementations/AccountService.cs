using System.Security.Claims;
using ElearningMvc.Common;
using ElearningMvc.Models.Entities;
using ElearningMvc.Models.InputModels;
using ElearningMvc.Security;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace ElearningMvc.Services.Implementations;

public class AccountService(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager) : IAccountService
{
    // Same message for unknown email and wrong password, so accounts cannot be enumerated.
    private const string InvalidCredentialsMessage = "Email və ya şifrə yalnışdır.";

    public async Task<(bool Succeeded, IEnumerable<string> Errors)> RegisterAsync(RegisterInputModel model)
    {
        var user = new AppUser
        {
            UserName = model.Email,
            Email = model.Email,
            FullName = model.FullName,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            return (false, result.Errors.Select(e => e.Description));
        }

        var roleResult = await userManager.AddToRoleAsync(user, AppRoles.Member);
        if (!roleResult.Succeeded)
        {
            return (false, roleResult.Errors.Select(e => e.Description));
        }

        // Automatically sign in the registered user
        await signInManager.SignInAsync(user, isPersistent: false);

        return (true, Enumerable.Empty<string>());
    }

    public async Task<OperationResult> LoginAsync(LoginInputModel model)
    {
        var user = await userManager.FindByEmailAsync(model.Email);
        if (user == null)
        {
            return OperationResult.Failure(InvalidCredentialsMessage);
        }

        var result = await signInManager.PasswordSignInAsync(
            user,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded)
        {
            return OperationResult.Success();
        }

        return OperationResult.Failure(result.IsLockedOut
            ? "Hesabınız müvəqqəti olaraq bloklanmışdır."
            : InvalidCredentialsMessage);
    }

    public async Task LogoutAsync()
    {
        await signInManager.SignOutAsync();
    }

    public async Task<AppUser?> GetCurrentUserAsync(ClaimsPrincipal principal)
    {
        return await userManager.GetUserAsync(principal);
    }
}
