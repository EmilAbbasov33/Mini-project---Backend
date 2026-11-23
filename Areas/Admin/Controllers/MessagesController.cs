using ElearningMvc.Extensions;
using ElearningMvc.Security;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = Permissions.Messages.Manage)]
public class MessagesController(IContactService contactService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(int page = 1, CancellationToken ct = default)
    {
        var messages = await contactService.GetMessagesPageAsync(page, ct);
        return View(messages);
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
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await contactService.DeleteMessageAsync(id, ct);
        if (result)
        {
            this.FlashSuccess("Mesaj uğurla silindi.");
        }
        else
        {
            this.FlashError("Mesaj tapılmadı.");
        }

        return RedirectToAction(nameof(Index));
    }
}
