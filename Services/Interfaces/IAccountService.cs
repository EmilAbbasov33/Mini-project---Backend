using ElearningMvc.Common;
using System.Security.Claims;
using ElearningMvc.Models.Entities;
using ElearningMvc.Models.InputModels;
using Microsoft.AspNetCore.Identity;

namespace ElearningMvc.Services.Interfaces;

public interface IAccountService
{
    Task<(bool Succeeded, IEnumerable<string> Errors)> RegisterAsync(RegisterInputModel model);
    Task<OperationResult> LoginAsync(LoginInputModel model);
    Task LogoutAsync();
    Task<AppUser?> GetCurrentUserAsync(ClaimsPrincipal principal);
}
