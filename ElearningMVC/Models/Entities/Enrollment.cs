using System.Linq.Expressions;

namespace ElearningMvc.Models.Entities;

public class Enrollment : BaseEntity
{
    /// <summary>The single rule for "still enrolled": every status except Cancelled.</summary>
    public static readonly Expression<Func<Enrollment, bool>> IsNotCancelled = e => e.Status != EnrollmentStatus.Cancelled;

    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Active;

    public int CourseId { get; set; }
    public Course? Course { get; set; }

    public string AppUserId { get; set; } = null!;
    public AppUser? AppUser { get; set; }

    /// <summary>The instructor the student chose; null when the course has none or the enrollment is older.</summary>
    public int? InstructorId { get; set; }
    public Instructor? Instructor { get; set; }
}
