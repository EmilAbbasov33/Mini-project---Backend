using System.Security.Claims;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Controllers;

public class CoursesController(
    ICourseService courseService,
    ICategoryService categoryService,
    IEnrollmentService enrollmentService,
    IReviewService reviewService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(int? categoryId = null, string? search = null, int page = 1, CancellationToken ct = default)
    {
        var model = new CourseListVM
        {
            Courses = await courseService.GetCoursesPageAsync(categoryId, search, page, publishedOnly: true, ct: ct),
            Categories = await categoryService.GetAllCategoriesAsync(activeOnly: true, ct),
            SelectedCategoryId = categoryId,
            SearchTerm = search
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken ct = default)
    {
        var course = await courseService.GetPublishedCourseByIdAsync(id, ct);
        if (course == null)
        {
            return NotFound();
        }

        // Guests have no id; being enrolled is also what allows writing a review.
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var isEnrolled = !string.IsNullOrEmpty(userId) && await enrollmentService.IsUserEnrolledAsync(id, userId, ct);

        var model = new CourseDetailVM
        {
            Course = course,
            IsUserEnrolled = isEnrolled,
            MyInstructorName = isEnrolled ? await enrollmentService.GetInstructorNameAsync(id, userId!, ct) : null,
            RelatedCourses = await courseService.GetRelatedCoursesAsync(id, course.CategoryId, count: 3, ct),
            Reviews = await reviewService.GetCourseReviewsAsync(id, userId, canReview: isEnrolled, ct)
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Enroll(int courseId, int? instructorId, CancellationToken ct = default)
    {
        this.Flash(await enrollmentService.EnrollUserAsync(courseId, instructorId, CurrentUserId, ct), "Təbriklər! Siz uğurla kursa yazıldınız.");
        return RedirectToAction(nameof(Details), new { id = courseId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Review(ReviewVM model, CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
        {
            this.FlashError(ModelState.AllErrors());
            return RedirectToAction(nameof(Details), null, new { id = model.CourseId }, "reviews");
        }

        var result = await reviewService.SubmitAsync(CurrentUserId, model, ct);
        if (result.IsNotFound)
        {
            return NotFound();
        }

        this.Flash(result, "Rəyiniz göndərildi.");
        return RedirectToAction(nameof(Details), null, new { id = model.CourseId }, "reviews");
    }

    /// <summary>[Authorize] actions always have a signed-in user, so the id is always there.</summary>
    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new InvalidOperationException("The signed-in user has no identifier claim.");
}
