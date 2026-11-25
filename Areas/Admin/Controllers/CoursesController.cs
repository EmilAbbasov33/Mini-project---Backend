using ElearningMvc.Models.Mapping;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ElearningMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class CoursesController(
    ICourseService courseService,
    ICategoryService categoryService,
    IInstructorService instructorService) : Controller
{
    [HttpGet]
    [Authorize(Policy = Permissions.Courses.View)]
    public async Task<IActionResult> Index(int page = 1, CancellationToken ct = default)
    {
        var courses = await courseService.GetCoursesPageAsync(page: page, pageSize: 20, ct: ct);
        return View(courses);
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
        model.AvailableInstructors = instructors.Select(i => new SelectListItem(i.FullName, i.Id.ToString()));
    }
}
