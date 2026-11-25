namespace ElearningMvc.Areas.Admin.ViewModels;

public sealed class AdminRolesPageVM
{
    public IReadOnlyList<RoleListItemVM> Roles { get; init; } = [];
    public RoleListItemVM? SelectedRole { get; init; }
    public ManagePermissionsVM? SelectedPermissions { get; init; }
    public int TotalPermissionsCount { get; init; }
}
