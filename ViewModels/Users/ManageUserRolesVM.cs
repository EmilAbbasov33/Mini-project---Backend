namespace ElearningMvc.ViewModels.Users;

public class ManageUserRolesVM
{
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public List<UserRoleSelection> Roles { get; set; } = new();
}

public class UserRoleSelection
{
    public string RoleName { get; set; } = string.Empty;
    public bool IsSelected { get; set; }
}
