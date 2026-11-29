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

        var isEnrolled = false;
        var reviews = new CourseReviewsVM
        {
            Items = await reviewService.GetApprovedAsync(id, ct),
            Form = new ReviewVM { CourseId = id }
        };

        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(userId))
            {
                isEnrolled = await enrollmentService.IsUserEnrolledAsync(id, userId, ct);
                reviews.CanReview = await reviewService.CanReviewAsync(id, userId, ct);

                // Pre-fill the form with the user's own review (approved or still waiting).
                var own = await reviewService.GetByUserAsync(id, userId, ct);
                if (own != null)
                {
                    reviews.HasOwnReview = true;
                    reviews.PendingOwn = await reviewService.GetPendingOwnAsync(id, userId, ct);
                    reviews.Form.Rating = own.Rating;
                    reviews.Form.Comment = own.Comment;
                }
            }
        }

        var relatedCourses = await courseService.GetRelatedCoursesAsync(id, course.CategoryId, count: 3, ct);

        var model = new CourseDetailVM
        {
            Course = course,
            IsUserEnrolled = isEnrolled,
            RelatedCourses = relatedCourses,
            Reviews = reviews
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Enroll(int courseId, CancellationToken ct = default)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            ReturnUrlStore.Remember(HttpContext, Url.Action("Details", new { id = courseId }));
            return RedirectToAction("Login", "Account");
        }

        var result = await enrollmentService.EnrollUserAsync(courseId, userId, ct);
        if (result.Succeeded)
        {
            this.FlashSuccess("Təbriklər! Siz uğurla kursa yazıldınız.");
        }
        else
        {
            this.FlashError(result.ErrorMessage);
        }

        return RedirectToAction(nameof(Details), new { id = courseId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Review(ReviewVM model, CancellationToken ct = default)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            ReturnUrlStore.Remember(HttpContext, Url.Action("Details", new { id = model.CourseId }) + "#reviews");
            return RedirectToAction("Login", "Account");
        }

        if (!ModelState.IsValid)
        {
            this.FlashError(string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
            return RedirectToAction(nameof(Details), null, new { id = model.CourseId }, "reviews");
        }

        var result = await reviewService.SubmitAsync(userId, model, ct);
        if (result.IsNotFound)
        {
            return NotFound();
        }

        if (result.Succeeded)
        {
            this.FlashSuccess("Rəyiniz göndərildi.");
        }
        else
        {
            this.FlashError(result.ErrorMessage);
        }

        return RedirectToAction(nameof(Details), null, new { id = model.CourseId }, "reviews");
    }
}
