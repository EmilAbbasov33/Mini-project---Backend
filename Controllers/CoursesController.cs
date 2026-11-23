using ElearningMvc.Extensions;
using System.Security.Claims;
using ElearningMvc.Models.ViewModels;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Controllers;

public class CoursesController(
    ICourseService courseService,
    ICategoryService categoryService,
    IEnrollmentService enrollmentService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(int? categoryId = null, string? search = null, int page = 1, CancellationToken ct = default)
    {
        var model = new CourseListViewModel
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
        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(userId))
            {
                isEnrolled = await enrollmentService.IsUserEnrolledAsync(id, userId, ct);
            }
        }

        var relatedCourses = await courseService.GetRelatedCoursesAsync(id, course.CategoryId, count: 3, ct);

        var model = new CourseDetailViewModel
        {
            Course = course,
            IsUserEnrolled = isEnrolled,
            RelatedCourses = relatedCourses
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
            return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Details", new { id = courseId }) });
        }

        var result = await enrollmentService.EnrollUserAsync(courseId, userId, ct);
        if (result.Succeeded)
        {
            this.FlashSuccess("Təbriklər! Siz uğurla kursa yazıldınız.");
        }
        else
        {
            this.FlashError(result.Error!);
        }

        return RedirectToAction(nameof(Details), new { id = courseId });
    }
}
