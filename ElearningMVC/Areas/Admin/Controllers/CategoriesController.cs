using ElearningMvc.Models.Mapping;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = Permissions.Categories.View)]
public class CategoriesController(
    ICategoryService categoryService,
    IAuthorizationService authorizationService) : Controller
{
    private const string FormPartial = "_CategoryForm";

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var list = (await categoryService.GetAllCategoriesAsync(activeOnly: false, ct)).ToList();
        var emptyCount = list.Count(c => c.CourseCount == 0);
        var canCreateCourse = emptyCount > 0 &&
            (await authorizationService.AuthorizeAsync(User, Permissions.Courses.Create)).Succeeded;

        // "Kurslara bax" links to the course list, so show it only to admins who may open that list.
        ViewData["CanViewCourses"] = (await authorizationService.AuthorizeAsync(User, Permissions.Courses.View)).Succeeded;

        this.SetAside(new AsideCardVM(
            Image: "categories.webp",
            Title: "Kartoteka",
            Summary: emptyCount > 0
                ? $"{emptyCount} kateqoriya boşdur, saytda boş görünür."
                : "Bütün kateqoriyalarda kurs var.",
            Stats:
            [
                new("Kateqoriya", list.Count.ToString()),
                new("Boş", emptyCount.ToString())
            ],
            ActionText: canCreateCourse ? "Kurs əlavə et" : null,
            ActionUrl: canCreateCourse ? Url.Action("Create", "Courses", new { area = "Admin" }) : null,
            SceneName: "Categories",
            SceneData: new VitrinSceneDataVM
            {
                TotalCategories = list.Count,
                EmptyCategories = emptyCount
            }));

        return View(list);
    }

    // Create and Edit open in a modal on the Index page: the GET actions return only the form partial.
    [HttpGet]
    [Authorize(Policy = Permissions.Categories.Create)]
    public IActionResult Create() =>
        Request.IsAjaxRequest()
            ? PartialView(FormPartial, new CategoryVM())
            : RedirectToAction(nameof(Index));

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Categories.Create)]
    public Task<IActionResult> Create(CategoryVM model, CancellationToken ct) =>
        this.SaveInModalAsync(model, () => categoryService.CreateCategoryAsync(model, ct),
            "Kateqoriya uğurla əlavə edildi.", FormPartial);

    [HttpGet]
    [Authorize(Policy = Permissions.Categories.Edit)]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        if (!Request.IsAjaxRequest())
        {
            return RedirectToAction(nameof(Index));
        }

        var entity = await categoryService.GetCategoryByIdAsync(id, ct);
        return entity is null ? NotFound() : PartialView(FormPartial, entity.ToViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Categories.Edit)]
    public Task<IActionResult> Edit(CategoryVM model, CancellationToken ct) =>
        this.SaveInModalAsync(model, () => categoryService.UpdateCategoryAsync(model, ct),
            "Kateqoriya uğurla yeniləndi.", FormPartial);

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Categories.Edit)]
    public async Task<IActionResult> Toggle(int id, bool isActive, CancellationToken ct)
    {
        var result = await categoryService.SetActiveAsync(id, isActive, ct);
        if (result.Succeeded)
            this.FlashSuccess(isActive ? "Kateqoriya saytda göstərilir." : "Kateqoriya saytdan gizlədildi.");
        else
            this.FlashError(result.ErrorMessage);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Categories.Delete)]
    public Task<IActionResult> Delete(int id, CancellationToken ct) =>
        this.DeleteAsync(() => categoryService.DeleteCategoryAsync(id, ct), "Kateqoriya uğurla silindi.");
}
