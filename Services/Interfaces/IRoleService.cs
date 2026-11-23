using System.Security.Claims;
using ElearningMvc.Common;
using ElearningMvc.Models.InputModels;
using ElearningMvc.Models.ViewModels;

namespace ElearningMvc.Services.Interfaces;

public interface IRoleService
{
    Task<IEnumerable<RoleViewModel>> GetAllRolesAsync();
    Task<RoleViewModel?> GetRoleByIdAsync(string roleId);
    Task<OperationResult> CreateRoleAsync(RoleInputModel model);
    Task<OperationResult> UpdateRoleAsync(RoleInputModel model);
    Task<OperationResult> DeleteRoleAsync(string roleId);

    Task<ManagePermissionsViewModel?> GetRolePermissionsAsync(string roleId);
    Task<OperationResult> UpdateRolePermissionsAsync(string roleId, IReadOnlyCollection<string> selectedPermissions, ClaimsPrincipal actor);
}
