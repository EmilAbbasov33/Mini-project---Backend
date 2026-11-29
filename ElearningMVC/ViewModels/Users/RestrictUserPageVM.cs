namespace ElearningMvc.ViewModels.Users;

public sealed record RestrictionHistoryItemVM(
    RestrictionType Type,
    string? Reason,
    DateTime CreatedAt,
    DateTime? Until,
    string CreatedByName,
    DateTime? LiftedAt,
    string? LiftedByName,
    bool IsActive);

/// <summary>Everything the account-status page shows: current state, the form and the history.</summary>
public sealed class RestrictUserPageVM
{
    public string UserId { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public IReadOnlyList<string> Roles { get; init; } = [];

    public AccountState State { get; init; }
    public DateTime? Until { get; init; }
    public string? Reason { get; init; }

    public RestrictUserVM Form { get; set; } = new();
    public IReadOnlyList<RestrictionHistoryItemVM> History { get; init; } = [];
}