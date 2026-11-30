namespace ElearningMvc.ViewModels.Roles;

public class ManagePermissionsVM
{
    public string RoleId { get; set; } = null!;
    public string RoleName { get; set; } = null!;
    public Dictionary<string, List<PermissionSelectionVM>> GroupedPermissions { get; set; } = new();
}
