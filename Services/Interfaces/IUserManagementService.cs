using System.Security.Claims;
using ElearningMvc.Common;
using ElearningMvc.Models.InputModels;
using ElearningMvc.Models.ViewModels;

namespace ElearningMvc.Services.Interfaces;

public interface IUserManagementService
{
    Task<IEnumerable<UserManagementViewModel>> GetAllUsersWithRolesAsync();
    Task<ManageUserRolesInputModel?> GetUserRolesForManagementAsync(string userId);
    Task<OperationResult> UpdateUserRolesAsync(string userId, IReadOnlyCollection<string> selectedRoles, ClaimsPrincipal actor);
}
