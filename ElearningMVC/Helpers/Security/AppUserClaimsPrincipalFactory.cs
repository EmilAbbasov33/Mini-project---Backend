using System.Security.Claims;
using ElearningMvc.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace ElearningMvc.Helpers.Security;

/// <summary>Puts the profile picture into the sign-in cookie so the navbar can show it without a database query per page.</summary>
public class AppUserClaimsPrincipalFactory(
    UserManager<AppUser> userManager,
    RoleManager<AppRole> roleManager,
    IOptions<IdentityOptions> options) : UserClaimsPrincipalFactory<AppUser, AppRole>(userManager, roleManager, options)
{
    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(AppUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);
        if (!string.IsNullOrEmpty(user.ProfilePictureUrl))
        {
            identity.AddClaim(new Claim(AppClaimTypes.ProfilePicture, user.ProfilePictureUrl));
        }

        return identity;
    }
}
