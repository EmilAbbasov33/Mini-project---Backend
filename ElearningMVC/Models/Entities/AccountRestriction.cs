namespace ElearningMvc.Models.Entities;

/// <summary>One freeze or ban of a user account; kept after it ends as the account's history.</summary>
public class AccountRestriction
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public AppUser? User { get; set; }

    public RestrictionType Type { get; set; }
    public string? Reason { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>When a freeze ends (UTC); null for a ban.</summary>
    public DateTime? Until { get; set; }

    /// <summary>Name of the admin at that moment, so the history survives renames.</summary>
    public string CreatedByName { get; set; } = string.Empty;

    public DateTime? LiftedAt { get; set; }
    public string? LiftedByName { get; set; }
}