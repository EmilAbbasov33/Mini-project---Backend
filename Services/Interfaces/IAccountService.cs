using ElearningMvc.Common;
using System.Security.Claims;
using ElearningMvc.Models.Entities;
using Microsoft.AspNetCore.Identity;

namespace ElearningMvc.Services.Interfaces;

public interface IAccountService
{
    Task<(bool Succeeded, IEnumerable<string> Errors)> RegisterAsync(RegisterVM model);
    Task<OperationResult> LoginAsync(LoginVM model);
    Task LogoutAsync();
    Task<AppUser?> GetCurrentUserAsync(ClaimsPrincipal principal);
}
