using ElearningMvc.Models.Mapping;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = Permissions.Instructors.View)]
public class InstructorsController(IInstructorService instructorService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var list = (await instructorService.GetInstructorListAsync(ct)).ToList();
        var homeCount = list.Count(i => i.ShowOnHomePage);
        var noCourseCount = list.Count(i => i.CourseCount == 0);

        this.SetAside(new AsideCardVM(
            Image: "instructors.webp",
            Title: "Müəllimlər otağı",
            Summary: $"Ana səhifədə {homeCount} təlimçi görünür.",
            Stats:
            [
                new("Təlimçi", list.Count.ToString()),
                new("Ana səhifədə", homeCount.ToString()),
                new("Kurssuz", noCourseCount.ToString())
            ],
            SceneName: "Instructors",
            SceneData: new VitrinSceneDataVM
            {
                TotalInstructors = list.Count,
                HomeInstructors = homeCount
            }));

        return View(list);
    }

    [HttpGet]
    [Authorize(Policy = Permissions.Instructors.Create)]
    public IActionResult Create() => View(new InstructorVM());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Instructors.Create)]
    public Task<IActionResult> Create(InstructorVM model, CancellationToken ct) =>
        this.SaveAsync(model, () => instructorService.CreateInstructorAsync(model, ct), "Təlimçi uğurla əlavə edildi.");

    [HttpGet]
    [Authorize(Policy = Permissions.Instructors.Edit)]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var entity = await instructorService.GetInstructorByIdAsync(id, ct);
        return entity is null ? NotFound() : View(entity.ToViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Instructors.Edit)]
    public Task<IActionResult> Edit(InstructorVM model, CancellationToken ct) =>
        this.SaveAsync(model, () => instructorService.UpdateInstructorAsync(model, ct), "Təlimçi məlumatları uğurla yeniləndi.");

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Instructors.Delete)]
    public Task<IActionResult> Delete(int id, CancellationToken ct) =>
        this.DeleteAsync(() => instructorService.DeleteInstructorAsync(id, ct), "Təlimçi uğurla silindi.");
}
