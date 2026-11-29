namespace ElearningMvc.Models.Entities;

public class CourseReview
{
    public int Id { get; set; }

    /// <summary>1 to 5 stars (also enforced by a check constraint).</summary>
    public int Rating { get; set; }

    public string Comment { get; set; } = string.Empty;

    /// <summary>Only approved reviews are shown on the course page and counted in the course rating.</summary>
    public bool IsApproved { get; set; }

    /// <summary>When the review was last submitted; editing a review sets it again.</summary>
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

    public int CourseId { get; set; }
    public Course? Course { get; set; }

    public string AppUserId { get; set; } = string.Empty;
    public AppUser? AppUser { get; set; }
}
