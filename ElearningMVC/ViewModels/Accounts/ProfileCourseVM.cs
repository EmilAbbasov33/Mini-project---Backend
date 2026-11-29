namespace ElearningMvc.ViewModels.Accounts;

/// <summary>One course the user is enrolled in, as listed on the profile page.</summary>
public record ProfileCourseVM(int CourseId, string Title, string Instructors, DateTime EnrolledAt, EnrollmentStatus Status);