namespace ElearningMvc.ViewModels.Roles;

public class ManagePermissionsVM
{
    public string RoleId { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public Dictionary<string, List<PermissionSelectionVM>> GroupedPermissions { get; set; } = new();
}
