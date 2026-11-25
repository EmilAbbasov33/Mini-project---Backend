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

    [HttpGet]
    public IActionResult Create() => View(new CategoryVM());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Create(CategoryVM model, CancellationToken ct) =>
        this.SaveAsync(model, () => categoryService.CreateCategoryAsync(model, ct), "Kateqoriya uğurla əlavə edildi.");

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var entity = await categoryService.GetCategoryByIdAsync(id, ct);
        return entity is null ? NotFound() : View(entity.ToViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Edit(CategoryVM model, CancellationToken ct) =>
        this.SaveAsync(model, () => categoryService.UpdateCategoryAsync(model, ct), "Kateqoriya uğurla yeniləndi.");

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Delete(int id, CancellationToken ct) =>
        this.DeleteAsync(() => categoryService.DeleteCategoryAsync(id, ct), "Kateqoriya uğurla silindi.");
}
