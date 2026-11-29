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
    IInstructorService instructorService,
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
        var vm = await courseService.GetAdminListAsync(visibility, search, categoryId, page, ct);
        vm = vm with { Categories = await categoryService.GetAllCategoriesAsync(activeOnly: false, ct) };
        var canCreate = (await authorizationService.AuthorizeAsync(User, Permissions.Courses.Create)).Succeeded;

        var courseAsideSummary = vm.TopCourse is (var topTitle, var topStudents)
            ? $"Ən çox tələbəsi olan kurs: {topTitle} ({topStudents} tələbə)."
            : "Hələ kurs əlavə olunmayıb.";

        this.SetAside(new AsideCardVM(
            Image: "courses.webp",
            Title: "Kitab rəfi",
            Summary: courseAsideSummary,
            Stats:
            [
                new("Kurs", vm.AllCount.ToString()),
                new("Saytda", vm.PublishedCount.ToString()),
                new("Gizli", vm.HiddenCount.ToString())
            ],
            ActionText: canCreate ? "Yeni kurs" : null,
            ActionUrl: canCreate ? Url.Action("Create") : null,
            SceneName: "Courses",
            SceneData: new VitrinSceneDataVM
            {
                VisibleCourses = vm.PublishedCount,
                HiddenCourses = vm.HiddenCount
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
            (ViewBag.EnrollmentCount, ViewBag.StudentCount) = await courseService.GetEnrollmentStatsAsync(model.Id, ct);
        }
    }
}
