using System.Security.Claims;
using ElearningMvc.Common;

namespace ElearningMvc.Services.Interfaces;

public interface IUserManagementService
{
    Task<IEnumerable<UserListItemVM>> GetAllUsersWithRolesAsync();
    Task<ManageUserRolesVM?> GetUserRolesForManagementAsync(string userId);
    Task<OperationResult> UpdateUserRolesAsync(string userId, IReadOnlyCollection<string> selectedRoles, ClaimsPrincipal actor);
}
