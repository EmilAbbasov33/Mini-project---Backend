using ElearningMvc.Data;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = Permissions.Messages.Manage)]
public class MessagesController(IContactService contactService, AppDbContext context) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(
        int? id = null,
        string? filter = null,
        int page = 1,
        CancellationToken ct = default)
    {
        var normalizedFilter = filter == "unread" ? "unread" : "all";

        var selected = id.HasValue ? await contactService.GetMessageByIdAsync(id.Value, ct) : null;
        if (selected != null && !selected.IsRead)
        {
            await contactService.MarkAsReadAsync(selected.Id, ct);
            selected.IsRead = true;
        }

        var allCount = await context.ContactMessages.CountAsync(ct);
        var unreadCount = await context.ContactMessages.CountAsync(m => !m.IsRead, ct);

        var query = context.ContactMessages.AsNoTracking();
        if (normalizedFilter == "unread")
            query = query.Where(m => !m.IsRead);

        var messages = await query
            .OrderByDescending(m => m.CreatedAt)
            .ThenByDescending(m => m.Id)
            .ToPagedResultAsync(page, pageSize: 20, ct);

        var vm = new AdminMessagesInboxVM
        {
            Messages = messages,
            SelectedMessage = selected,
            Filter = normalizedFilter,
            AllCount = allCount,
            UnreadCount = unreadCount
        };

        this.SetAside(new AsideCardVM(
            Image: "messages.webp",
            Title: "Poçt qutusu",
            Summary: unreadCount > 0
                ? $"{unreadCount} müraciət cavab gözləyir."
                : "Bütün müraciətlər oxunub.",
            Stats:
            [
                new("Cəmi", allCount.ToString()),
                new("Oxunmamış", unreadCount.ToString())
            ],
            SceneName: "Messages",
            SceneData: new VitrinSceneDataVM
            {
                UnreadMessages = unreadCount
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
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await contactService.DeleteMessageAsync(id, ct);
        if (result)
        {
            this.FlashSuccess("Müraciət uğurla silindi.");
        }
        else
        {
            this.FlashError("Müraciət tapılmadı.");
        }

        return RedirectToAction(nameof(Index));
    }
}
