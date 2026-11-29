namespace ElearningMvc.ViewModels.Reviews;

/// <summary>An approved course review offered in the testimonial form's picker.</summary>
public sealed record ReviewSourceVM(int Id, string AuthorName, string? AuthorImageUrl, string CourseTitle, int Rating, string Comment, OccupationStatus Occupation, string? JobTitle)
{
    /// <summary>Profession text for a testimonial made from this review.</summary>
    public string ProfessionText => OccupationLabels.Describe(Occupation, JobTitle) ?? OccupationLabels.Unspecified;
}