using System.Security.Claims;
using ElearningMvc.Common;

namespace ElearningMvc.Services.Interfaces;

public interface IRoleService
{
    Task<IEnumerable<RoleListItemVM>> GetAllRolesAsync();
    Task<RoleListItemVM?> GetRoleByIdAsync(string roleId);
    Task<OperationResult> CreateRoleAsync(RoleVM model);
    Task<OperationResult> UpdateRoleAsync(RoleVM model);
    Task<OperationResult> DeleteRoleAsync(string roleId);

    Task<ManagePermissionsVM?> GetRolePermissionsAsync(string roleId);
    Task<OperationResult> UpdateRolePermissionsAsync(string roleId, IReadOnlyCollection<string> selectedPermissions, ClaimsPrincipal actor);
}
