using ElearningMvc.Extensions;
using ElearningMvc.Models.InputModels;
using ElearningMvc.Models.Mapping;
using ElearningMvc.Security;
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
    public IActionResult Create() => View(new InstructorInputModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(InstructorInputModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await instructorService.CreateInstructorAsync(model, ct);
        this.FlashSuccess("Təlimçi uğurla əlavə edildi.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var entity = await instructorService.GetInstructorByIdAsync(id, ct);
        return entity == null ? NotFound() : View(entity.ToInputModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(InstructorInputModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await instructorService.UpdateInstructorAsync(model, ct);
        if (result.IsNotFound)
        {
            return NotFound();
        }

        this.FlashSuccess("Təlimçi məlumatları uğurla yeniləndi.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await instructorService.DeleteInstructorAsync(id, ct);
        if (result.Succeeded)
        {
            this.FlashSuccess("Təlimçi uğurla silindi.");
        }
        else
        {
            this.FlashError(result.Error!);
        }

        return RedirectToAction(nameof(Index));
    }
}
