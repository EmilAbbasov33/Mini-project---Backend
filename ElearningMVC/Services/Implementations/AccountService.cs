using ElearningMvc.Data;
using ElearningMvc.Models.Entities;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Services.Implementations;

public class AccountService(
    AppDbContext context,
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager,
    IFileService fileService) : IAccountService
{
    private const string ImageFolder = "users";

    // Same message for unknown email and wrong password, so accounts cannot be enumerated.
    private const string InvalidCredentialsMessage = "Email və ya şifrə yalnışdır.";

    public async Task<(bool Succeeded, IEnumerable<string> Errors)> RegisterAsync(RegisterVM model)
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

        var roleResult = await userManager.AddToRoleAsync(user, nameof(Roles.Member));
        if (!roleResult.Succeeded)
        {
            return (false, roleResult.Errors.Select(e => e.Description));
        }

        // Automatically sign in the registered user
        await signInManager.SignInAsync(user, isPersistent: false);

        return (true, []);
    }

    public async Task<OperationResult> LoginAsync(LoginVM model)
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
            ? await GetLockedOutMessageAsync(user, model.Password)
            : InvalidCredentialsMessage);
    }

    /// <summary>
    /// Explains an admin freeze or ban (date, reason), but only to someone who typed the right password;
    /// everybody else gets the usual message so the account status is not leaked.
    /// </summary>
    private async Task<string> GetLockedOutMessageAsync(AppUser user, string password)
    {
        var now = DateTime.UtcNow;
        var active = (await context.AccountRestrictions
                .AsNoTracking()
                .Where(r => r.UserId == user.Id && r.LiftedAt == null)
                .ToListAsync())
            .Where(r => RestrictionRules.IsActive(r, now))
            .OrderByDescending(r => r.CreatedAt)
            .FirstOrDefault();

        // No admin restriction: Identity locked it after too many wrong passwords.
        if (active == null) return "Hesabınız müvəqqəti olaraq bloklanmışdır.";

        if (!await userManager.CheckPasswordAsync(user, password)) return InvalidCredentialsMessage;

        var reason = string.IsNullOrWhiteSpace(active.Reason) ? string.Empty : $" Səbəb: {active.Reason}";
        return active.Type == RestrictionType.Ban
            ? $"Hesabınız daimi olaraq bloklanıb.{reason}"
            : $"Hesabınız {active.Until:dd.MM.yyyy} tarixinədək dondurulub.{reason}";
    }

    public async Task<ProfileVM?> GetProfileAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        return user == null
            ? null
            : new ProfileVM
            {
                FullName = user.FullName,
                Email = user.Email,
                ExistingImageUrl = user.ProfilePictureUrl,
                Occupation = user.Occupation,
                JobTitle = user.JobTitle
            };
    }

    public async Task<OperationResult> UpdateProfileAsync(string userId, ProfileVM model)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return OperationResult.NotFound("İstifadəçi tapılmadı.");
        }

        // The picture URL from the form is never trusted; the current one is read from the account.
        var currentUrl = user.ProfilePictureUrl;
        var removeOnly = model.RemoveImage && model.ImageFile == null;
        user.FullName = model.FullName.Trim();
        user.Occupation = model.Occupation;
        user.JobTitle = model.Occupation == OccupationStatus.Working ? model.JobTitle?.Trim() : null;

        try
        {
            await ImageReplacement.SaveWithImageAsync(
                fileService, model.ImageFile, currentUrl, ImageFolder,
                url => user.ProfilePictureUrl = removeOnly ? null : url,
                async () =>
                {
                    var result = await userManager.UpdateAsync(user);
                    if (!result.Succeeded)
                    {
                        throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));
                    }
                });
        }
        catch (InvalidOperationException ex)
        {
            return OperationResult.Failure(ex.Message);
        }

        if (removeOnly)
        {
            fileService.DeleteFile(currentUrl); // Only files under wwwroot/uploads are ever deleted.
        }

        // Rebuild the sign-in cookie so the navbar shows the new picture right away.
        await signInManager.RefreshSignInAsync(user);
        return OperationResult.Success();
    }

    public Task LogoutAsync() => signInManager.SignOutAsync();
}
