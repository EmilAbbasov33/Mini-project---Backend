namespace ElearningMvc.ViewModels.Roles;

public class ManagePermissionsVM
{
    public string RoleId { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public Dictionary<string, List<PermissionSelection>> GroupedPermissions { get; set; } = new();
}

public class PermissionSelection
{
    public string PermissionValue { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public bool IsSelected { get; set; }
}
