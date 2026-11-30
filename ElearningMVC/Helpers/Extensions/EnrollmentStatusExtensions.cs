namespace ElearningMvc.Helpers.Extensions;

public static class EnrollmentStatusExtensions
{
    /// <summary>The status name shown to students and in the admin panel (one place for every page).</summary>
    public static string ToLabel(this EnrollmentStatus status) => status switch
    {
        EnrollmentStatus.Active => "Davam edir",
        EnrollmentStatus.Completed => "Bitirib",
        EnrollmentStatus.Cancelled => "Dayandırılıb",
        _ => status.ToString()
    };
}
