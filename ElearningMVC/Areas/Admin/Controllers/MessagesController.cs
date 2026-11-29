using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = Permissions.Messages.View)]
public class MessagesController(IContactService contactService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(
        int? id = null,
        string? filter = null,
        int page = 1,
        CancellationToken ct = default)
    {
        var vm = await contactService.GetInboxAsync(id, filter, page, ct);

        this.SetAside(new AsideCardVM(
            Image: "messages.webp",
            Title: "Poçt qutusu",
            Summary: vm.UnreadCount > 0
                ? $"{vm.UnreadCount} müraciət cavab gözləyir."
                : "Bütün müraciətlər oxunub.",
            Stats:
            [
                new("Cəmi", vm.AllCount.ToString()),
                new("Oxunmamış", vm.UnreadCount.ToString())
            ],
            SceneName: "Messages",
            SceneData: new VitrinSceneDataVM
            {
                UnreadMessages = vm.UnreadCount
            }));

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var message = await contactService.GetMessageByIdAsync(id, ct);
        if (message == null) return NotFound();

        if (!message.IsRead)
        {
            await contactService.MarkAsReadAsync(id, ct);
        }

        return View(message);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Messages.Delete)]
    public Task<IActionResult> Delete(int id, CancellationToken ct) =>
        this.DeleteAsync(() => contactService.DeleteMessageAsync(id, ct), "Müraciət uğurla silindi.");
}
