namespace ElearningMvc.ViewModels.Users;

public class ManageUserRolesVM
{
    public string UserId { get; set; } = null!;
    public string UserName { get; set; } = null!;
    public string UserEmail { get; set; } = null!;
    public List<UserRoleSelectionVM> Roles { get; set; } = new();
}
