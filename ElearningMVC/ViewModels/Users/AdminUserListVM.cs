namespace ElearningMvc.ViewModels.Users;

public sealed class AdminUserListVM
{
    public IReadOnlyList<UserListItemVM> Users { get; init; } = [];
    public IReadOnlyList<RoleListItemVM> AvailableRoles { get; init; } = [];
    public IReadOnlyDictionary<string, int> EnrollmentCounts { get; init; } = new Dictionary<string, int>();
    public string? Search { get; init; }
    public string? CurrentUserId { get; init; }
    public bool IsActorSuperAdmin { get; init; }

    /// <summary>Whether the signed-in admin may freeze, ban and re-activate accounts.</summary>
    public bool CanRestrict { get; init; }

    /// <summary>"active", "frozen", "banned" or null for everybody.</summary>
    public string? Status { get; init; }
    public int AllCount { get; init; }
    public int ActiveCount { get; init; }
    public int FrozenCount { get; init; }
    public int BannedCount { get; init; }
}
