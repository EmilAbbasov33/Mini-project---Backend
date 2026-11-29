using System.Linq.Expressions;

namespace ElearningMvc.Models.Entities;

public class Enrollment
{
    /// <summary>The single rule for "still enrolled": every status except Cancelled.</summary>
    public static readonly Expression<Func<Enrollment, bool>> IsNotCancelled = e => e.Status != EnrollmentStatus.Cancelled;

    public int Id { get; set; }
    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Active;

    public int CourseId { get; set; }
    public Course? Course { get; set; }

    public string AppUserId { get; set; } = string.Empty;
    public AppUser? AppUser { get; set; }
}
