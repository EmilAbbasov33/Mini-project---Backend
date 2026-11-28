namespace ElearningMvc.ViewModels.Roles;

public class RoleListItemVM
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int UsersCount { get; set; }
    public int PermissionsCount { get; set; }
}
