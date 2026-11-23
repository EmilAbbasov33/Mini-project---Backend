using ElearningMvc.Extensions;
using ElearningMvc.Models.InputModels;
using ElearningMvc.Models.Mapping;
using ElearningMvc.Security;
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
        var model = new CourseInputModel();
        await FillDropdownsAsync(model, ct);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Courses.Create)]
    public async Task<IActionResult> Create(CourseInputModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            await FillDropdownsAsync(model, ct);
            return View(model);
        }

        var result = await courseService.CreateCourseAsync(model, ct);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            await FillDropdownsAsync(model, ct);
            return View(model);
        }

        this.FlashSuccess("Kurs uğurla əlavə edildi.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Policy = Permissions.Courses.Edit)]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var course = await courseService.GetCourseByIdAsync(id, ct);
        if (course == null) return NotFound();

        var model = course.ToInputModel();
        await FillDropdownsAsync(model, ct);

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Courses.Edit)]
    public async Task<IActionResult> Edit(CourseInputModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            await FillDropdownsAsync(model, ct);
            return View(model);
        }

        var result = await courseService.UpdateCourseAsync(model, ct);
        if (result.IsNotFound)
        {
            return NotFound();
        }

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            await FillDropdownsAsync(model, ct);
            return View(model);
        }

        this.FlashSuccess("Kurs məlumatları uğurla yeniləndi.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Courses.Delete)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await courseService.DeleteCourseAsync(id, ct);
        if (result.Succeeded)
        {
            this.FlashSuccess("Kurs uğurla silindi.");
        }
        else
        {
            this.FlashError(result.Error!);
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task FillDropdownsAsync(CourseInputModel model, CancellationToken ct)
    {
        var categories = await categoryService.GetAllCategoriesAsync(activeOnly: false, ct);
        var instructors = await instructorService.GetAllInstructorsAsync(ct);
        model.AvailableCategories = categories.Select(c => new SelectListItem(c.Name, c.Id.ToString()));
        model.AvailableInstructors = instructors.Select(i => new SelectListItem(i.FullName, i.Id.ToString()));
    }
}
