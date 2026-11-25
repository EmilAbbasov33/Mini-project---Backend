using ElearningMvc.Models.Mapping;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = Permissions.Instructors.Manage)]
public class InstructorsController(IInstructorService instructorService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        return View(await instructorService.GetInstructorListAsync(ct));
    }

    [HttpGet]
    public IActionResult Create() => View(new InstructorVM());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Create(InstructorVM model, CancellationToken ct) =>
        this.SaveAsync(model, () => instructorService.CreateInstructorAsync(model, ct), "Təlimçi uğurla əlavə edildi.");

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var entity = await instructorService.GetInstructorByIdAsync(id, ct);
        return entity is null ? NotFound() : View(entity.ToViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Edit(InstructorVM model, CancellationToken ct) =>
        this.SaveAsync(model, () => instructorService.UpdateInstructorAsync(model, ct), "Təlimçi məlumatları uğurla yeniləndi.");

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Delete(int id, CancellationToken ct) =>
        this.DeleteAsync(() => instructorService.DeleteInstructorAsync(id, ct), "Təlimçi uğurla silindi.");
}
