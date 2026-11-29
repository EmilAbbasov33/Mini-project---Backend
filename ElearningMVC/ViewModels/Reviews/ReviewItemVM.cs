namespace ElearningMvc.ViewModels.Reviews;

/// <summary>One review as shown on the course page (approved reviews and the author's own pending review).</summary>
public sealed record ReviewItemVM(int Id, string AuthorName, string? AuthorImageUrl, int Rating, string Comment, DateTime SubmittedAt, OccupationStatus Occupation, string? JobTitle, bool IsApproved = true)
{
    /// <summary>"Tələbə", the author's job title, or null when they did not say.</summary>
    public string? OccupationText => OccupationLabels.Describe(Occupation, JobTitle);
}
