namespace ElearningMvc.Areas.Admin.ViewModels;

public sealed class AdminUserListVM
{
    public IReadOnlyList<UserListItemVM> Users { get; init; } = [];
    public IReadOnlyList<RoleListItemVM> AvailableRoles { get; init; } = [];
    public IReadOnlyDictionary<string, int> EnrollmentCounts { get; init; } = new Dictionary<string, int>();
    public string? Search { get; init; }
    public string? CurrentUserId { get; init; }
    public bool IsActorSuperAdmin { get; init; }
}
