using System.Security.Claims;

namespace ElearningMvc.Services.Interfaces;

public interface IUserManagementService
{
    Task<IEnumerable<UserListItemVM>> GetAllUsersWithRolesAsync();
    Task<UserDetailsVM?> GetUserDetailsAsync(string userId);
    Task<ManageUserRolesVM?> GetUserRolesForManagementAsync(string userId);
    Task<OperationResult> UpdateUserRolesAsync(string userId, IReadOnlyCollection<string> selectedRoles, ClaimsPrincipal actor);

    Task<RestrictUserPageVM?> GetRestrictionPageAsync(string userId);
    Task<OperationResult> RestrictAsync(RestrictUserVM model, ClaimsPrincipal actor);
    Task<OperationResult> LiftRestrictionAsync(string userId, ClaimsPrincipal actor);
}
