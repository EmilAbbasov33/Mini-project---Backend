using System.Security.Claims;

namespace ElearningMvc.Services.Interfaces;

public interface IRoleService
{
    Task<IReadOnlyList<RoleListItemVM>> GetAllRolesAsync();
    Task<RoleListItemVM?> GetRoleByIdAsync(string roleId);
    Task<OperationResult> CreateRoleAsync(RoleVM model);
    Task<OperationResult> UpdateRoleAsync(RoleVM model, ClaimsPrincipal actor);
    Task<OperationResult> DeleteRoleAsync(string roleId, ClaimsPrincipal actor);

    Task<ManagePermissionsVM?> GetRolePermissionsAsync(string roleId);
    Task<OperationResult> UpdateRolePermissionsAsync(string roleId, IReadOnlyCollection<string> selectedPermissions, ClaimsPrincipal actor);
}
