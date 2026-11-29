namespace ElearningMvc.Helpers.Constants;

public static class OccupationLabels
{
    public const string Student = "Tələbə";

    /// <summary>Used where a profession text is required but the user did not say what they do.</summary>
    public const string Unspecified = "İstifadəçi";

    /// <summary>"Tələbə" for students, the job title for working users, otherwise null.</summary>
    public static string? Describe(OccupationStatus status, string? jobTitle) => status switch
    {
        OccupationStatus.Student => Student,
        OccupationStatus.Working => string.IsNullOrWhiteSpace(jobTitle) ? null : jobTitle,
        _ => null
    };
}