using ElearningMvc.Extensions;
using ElearningMvc.Models.InputModels;
using ElearningMvc.Models.Mapping;
using ElearningMvc.Security;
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
    public IActionResult Create() => View(new CategoryInputModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryInputModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await categoryService.CreateCategoryAsync(model, ct);
        this.FlashSuccess("Kateqoriya uğurla əlavə edildi.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var entity = await categoryService.GetCategoryByIdAsync(id, ct);
        return entity == null ? NotFound() : View(entity.ToInputModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CategoryInputModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await categoryService.UpdateCategoryAsync(model, ct);
        if (result.IsNotFound)
        {
            return NotFound();
        }

        this.FlashSuccess("Kateqoriya uğurla yeniləndi.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await categoryService.DeleteCategoryAsync(id, ct);
        if (result.Succeeded)
        {
            this.FlashSuccess("Kateqoriya uğurla silindi.");
        }
        else
        {
            this.FlashError(result.Error!);
        }

        return RedirectToAction(nameof(Index));
    }
}
