using ElearningMvc.Data;
using ElearningMvc.Models.Entities;
using ElearningMvc.Models.Mapping;
using ElearningMvc.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Services.Implementations;

public class ContactService(AppDbContext context) : IContactService
{
    public async Task<int> SendMessageAsync(ContactVM model, string? userId = null, CancellationToken ct = default)
    {
        var message = model.ToEntity();
        message.UserId = userId;

        context.ContactMessages.Add(message);
        await context.SaveChangesAsync(ct);
        return message.Id;
    }

    public Task<ContactMessage?> GetMessageByIdAsync(int id, CancellationToken ct = default) =>
        context.ContactMessages.AsNoTracking().Include(m => m.AppUser).FirstOrDefaultAsync(m => m.Id == id, ct);

    public async Task<bool> MarkAsReadAsync(int id, CancellationToken ct = default) =>
        await context.ContactMessages
            .Where(m => m.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.IsRead, true), ct) > 0;

    public async Task<OperationResult> DeleteMessageAsync(int id, CancellationToken ct = default)
    {
        var message = await context.ContactMessages.FindAsync([id], ct);
        if (message == null) return OperationResult.NotFound("Müraciət tapılmadı.");

        context.ContactMessages.Remove(message);
        await context.SaveChangesAsync(ct);
        return OperationResult.Success();
    }

    public Task<int> GetUnreadCountAsync(CancellationToken ct = default) =>
        context.ContactMessages.CountAsync(m => !m.IsRead, ct);

    public async Task<AdminMessagesInboxVM> GetInboxAsync(int? selectedId, string? filter, int page, CancellationToken ct = default)
    {
        var unreadOnly = filter == "unread";

        var selected = selectedId is int id ? await GetMessageByIdAsync(id, ct) : null;
        if (selected is { IsRead: false })
        {
            await MarkAsReadAsync(selected.Id, ct);
            selected.IsRead = true;
        }

        var query = context.ContactMessages.AsNoTracking();
        if (unreadOnly)
            query = query.Where(m => !m.IsRead);

        return new AdminMessagesInboxVM
        {
            Messages = await query
                .OrderByDescending(m => m.CreatedAt)
                .ThenByDescending(m => m.Id)
                .ToPagedResultAsync(page, pageSize: 20, ct),
            SelectedMessage = selected,
            Filter = unreadOnly ? "unread" : "all",
            AllCount = await context.ContactMessages.CountAsync(ct),
            UnreadCount = await GetUnreadCountAsync(ct)
        };
    }
}
