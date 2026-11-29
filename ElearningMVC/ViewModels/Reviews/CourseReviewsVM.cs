namespace ElearningMvc.ViewModels.Reviews;

/// <summary>Everything the course page needs for its reviews section.</summary>
public class CourseReviewsVM
{
    public IReadOnlyList<ReviewItemVM> Items { get; set; } = [];

    /// <summary>Pre-filled with the signed-in user's own review when there is one.</summary>
    public ReviewVM Form { get; set; } = new();

    public bool HasOwnReview { get; set; }

    /// <summary>The signed-in user's own review while it is not approved yet; only they see it.</summary>
    public ReviewItemVM? PendingOwn { get; set; }
}
