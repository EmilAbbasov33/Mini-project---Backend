namespace ElearningMvc.Models.ViewModels;

public class RoleViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int UsersCount { get; set; }
    public int PermissionsCount { get; set; }
}

public class ManagePermissionsViewModel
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
