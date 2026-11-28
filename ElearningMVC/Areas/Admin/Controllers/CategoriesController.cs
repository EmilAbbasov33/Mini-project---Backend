using ElearningMvc.Models.Mapping;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = Permissions.Categories.Manage)]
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
    public IActionResult Create() =>
        Request.IsAjaxRequest()
            ? PartialView(FormPartial, new CategoryVM())
            : RedirectToAction(nameof(Index));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Create(CategoryVM model, CancellationToken ct) =>
        this.SaveInModalAsync(model, () => categoryService.CreateCategoryAsync(model, ct),
            "Kateqoriya uğurla əlavə edildi.", FormPartial);

    [HttpGet]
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
    public Task<IActionResult> Edit(CategoryVM model, CancellationToken ct) =>
        this.SaveInModalAsync(model, () => categoryService.UpdateCategoryAsync(model, ct),
            "Kateqoriya uğurla yeniləndi.", FormPartial);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Delete(int id, CancellationToken ct) =>
        this.DeleteAsync(() => categoryService.DeleteCategoryAsync(id, ct), "Kateqoriya uğurla silindi.");
}
