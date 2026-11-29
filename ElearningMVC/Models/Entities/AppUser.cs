using Microsoft.AspNetCore.Identity;

namespace ElearningMvc.Models.Entities;

public class AppUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public string? ProfilePictureUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public OccupationStatus Occupation { get; set; }

    /// <summary>Optional; only the user sees it, on their own profile.</summary>
    public DateOnly? BirthDate { get; set; }

    public Gender Gender { get; set; }

    /// <summary>Only meaningful while <see cref="Occupation"/> is Working.</summary>
    public string? JobTitle { get; set; }

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
