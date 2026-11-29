using ElearningMvc.Data;
using ElearningMvc.Models.Mapping;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class CoursesController(
    ICourseService courseService,
    ICategoryService categoryService,
    IInstructorService instructorService,
    AppDbContext context,
    IAuthorizationService authorizationService) : Controller
{
    [HttpGet]
    [Authorize(Policy = Permissions.Courses.View)]
    public async Task<IActionResult> Index(
        string? visibility = null,
        string? search = null,
        int? categoryId = null,
        int page = 1,
        CancellationToken ct = default)
    {
        var normalizedVis = visibility is "published" or "hidden" ? visibility : "all";

        var allCount = await context.Courses.CountAsync(ct);
        var publishedCount = await context.Courses.CountAsync(c => c.IsPublished, ct);
        var maxStudents = await context.Courses.MaxAsync(c => (int?)c.StudentCount, ct) ?? 0;

        var query = context.Courses
            .Include(c => c.Category)
            .Include(c => c.Instructors)
            .AsNoTracking();

        if (normalizedVis == "published")
            query = query.Where(c => c.IsPublished);
        else if (normalizedVis == "hidden")
            query = query.Where(c => !c.IsPublished);

        if (categoryId is > 0)
            query = query.Where(c => c.CategoryId == categoryId.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            query = query.Where(c =>
                c.Title.Contains(s) ||
                c.Description.Contains(s) ||
                c.Instructors.Any(i => i.FullName.Contains(s)));
        }

        var courses = await query
            .OrderByDescending(c => c.CreatedAt)
            .ThenByDescending(c => c.Id)
            .ToPagedResultAsync(page, pageSize: 20, ct);

        var categories = await categoryService.GetAllCategoriesAsync(activeOnly: false, ct);

        var hiddenCount = allCount - publishedCount;
        var topCourse = allCount > 0
            ? await context.Courses
                .AsNoTracking()
                .OrderByDescending(c => c.StudentCount)
                .ThenBy(c => c.Id)
                .Select(c => new { c.Title, c.StudentCount })
                .FirstOrDefaultAsync(ct)
            : null;
        var canCreate = (await authorizationService.AuthorizeAsync(User, Permissions.Courses.Create)).Succeeded;

        var vm = new AdminCourseListVM
        {
            Courses = courses,
            Categories = categories,
            Visibility = normalizedVis,
            Search = search,
            CategoryId = categoryId,
            AllCount = allCount,
            PublishedCount = publishedCount,
            HiddenCount = hiddenCount,
            MaxStudents = Math.Max(maxStudents, 1)
        };

        var courseAsideSummary = topCourse is not null
            ? $"Ən çox tələbəsi olan kurs: {topCourse.Title} ({topCourse.StudentCount} tələbə)."
            : "Hələ kurs əlavə olunmayıb.";

        this.SetAside(new AsideCardVM(
            Image: "courses.webp",
            Title: "Kitab rəfi",
            Summary: courseAsideSummary,
            Stats:
            [
                new("Kurs", allCount.ToString()),
                new("Saytda", publishedCount.ToString()),
                new("Gizli", hiddenCount.ToString())
            ],
            ActionText: canCreate ? "Yeni kurs" : null,
            ActionUrl: canCreate ? Url.Action("Create") : null,
            SceneName: "Courses",
            SceneData: new VitrinSceneDataVM
            {
                VisibleCourses = publishedCount,
                HiddenCourses = hiddenCount
            }));

        return View(vm);
    }

    [HttpGet]
    [Authorize(Policy = Permissions.Courses.Create)]
    public async Task<IActionResult> Create(CancellationToken ct)
    {
        var model = new CourseVM();
        await FillDropdownsAsync(model, ct);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Courses.Create)]
    public Task<IActionResult> Create(CourseVM model, CancellationToken ct) =>
        this.SaveAsync(
            model,
            () => courseService.CreateCourseAsync(model, ct),
            "Kurs uğurla əlavə edildi.",
            reload: () => FillDropdownsAsync(model, ct));

    [HttpGet]
    [Authorize(Policy = Permissions.Courses.Edit)]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var course = await courseService.GetCourseByIdAsync(id, ct);
        if (course == null) return NotFound();

        var model = course.ToViewModel();
        await FillDropdownsAsync(model, ct);

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Courses.Edit)]
    public Task<IActionResult> Edit(CourseVM model, CancellationToken ct) =>
        this.SaveAsync(
            model,
            () => courseService.UpdateCourseAsync(model, ct),
            "Kurs məlumatları uğurla yeniləndi.",
            reload: () => FillDropdownsAsync(model, ct));

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Courses.Delete)]
    public Task<IActionResult> Delete(int id, CancellationToken ct) =>
        this.DeleteAsync(() => courseService.DeleteCourseAsync(id, ct), "Kurs uğurla silindi.");

    private async Task FillDropdownsAsync(CourseVM model, CancellationToken ct)
    {
        var categories = await categoryService.GetAllCategoriesAsync(activeOnly: false, ct);
        var instructors = await instructorService.GetAllInstructorsAsync(ct);
        model.AvailableCategories = categories.Select(c => new SelectListItem(c.Name, c.Id.ToString()));
        model.AvailableInstructors = instructors.Select(i => new SelectListItem(i.FullName, i.Id.ToString(), model.InstructorIds.Contains(i.Id)));

        if (model.Id > 0)
        {
            ViewBag.EnrollmentCount = await context.Enrollments.CountAsync(e => e.CourseId == model.Id, ct);
            ViewBag.StudentCount = await context.Courses
                .Where(c => c.Id == model.Id)
                .Select(c => c.StudentCount)
                .FirstOrDefaultAsync(ct);
        }
    }
}
