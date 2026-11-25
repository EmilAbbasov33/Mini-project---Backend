using ElearningMvc.Models.Mapping;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = Permissions.Categories.Manage)]
public class CategoriesController(ICategoryService categoryService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        return View(await categoryService.GetAllCategoriesAsync(activeOnly: false, ct));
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
