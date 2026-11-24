namespace ElearningMvc.ViewModels.Users;

public class ManageUserRolesVM
{
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public List<UserRoleSelectionVM> Roles { get; set; } = new();
}
