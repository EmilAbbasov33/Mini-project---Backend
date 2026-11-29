using ElearningMvc.ViewModels.Accounts;

namespace ElearningMvc.ViewModels.Users;

/// <summary>Everything the admin "user details" page shows about one account.</summary>
public sealed class UserDetailsVM
{
    public string Id { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string? ProfilePictureUrl { get; init; }
    public DateTime CreatedAt { get; init; }

    public DateOnly? BirthDate { get; init; }
    public Gender Gender { get; init; }
    public OccupationStatus Occupation { get; init; }
    public string? JobTitle { get; init; }

    public IReadOnlyList<string> Roles { get; init; } = [];
    public AccountState State { get; init; }
    public DateTime? RestrictedUntil { get; init; }

    /// <summary>The newest freeze or ban, active or not; null when the account was never restricted.</summary>
    public RestrictionHistoryItemVM? LastRestriction { get; init; }

    public IReadOnlyList<ProfileCourseVM> Courses { get; init; } = [];

    /// <summary>Set by the controller: the signed-in admin looks at their own account.</summary>
    public bool IsSelf { get; set; }

    /// <summary>Set by the controller: the admin holds the Users.Restrict permission.</summary>
    public bool CanSeeRestrictions { get; set; }

    /// <summary>Set by the controller: the admin may freeze, ban or re-activate this very account.</summary>
    public bool CanRestrict { get; set; }

    public int? Age
    {
        get
        {
            if (BirthDate is not { } birth) return null;
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            return today.Year - birth.Year - (today < birth.AddYears(today.Year - birth.Year) ? 1 : 0);
        }
    }

    public int ActiveCourses => Courses.Count(c => c.Status == EnrollmentStatus.Active);
    public int CompletedCourses => Courses.Count(c => c.Status == EnrollmentStatus.Completed);
    public int CourseCount => Courses.Count(c => c.Status != EnrollmentStatus.Cancelled);
}