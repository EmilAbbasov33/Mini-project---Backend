using ElearningMvc.Common;
using ElearningMvc.Data;
using ElearningMvc.Models.Entities;
using ElearningMvc.Models.InputModels;
using ElearningMvc.Models.Mapping;
using ElearningMvc.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Services.Implementations;

public class ContactService(AppDbContext context) : IContactService
{
    public async Task<int> SendMessageAsync(ContactMessageInputModel model, CancellationToken ct = default)
    {
        var message = model.ToEntity();

        context.ContactMessages.Add(message);
        await context.SaveChangesAsync(ct);
        return message.Id;
    }

    public async Task<PagedResult<ContactMessage>> GetMessagesPageAsync(int page = 1, CancellationToken ct = default)
    {
        return await context.ContactMessages
            .AsNoTracking()
            .OrderByDescending(m => m.CreatedAt)
            .ThenByDescending(m => m.Id)
            .ToPagedResultAsync(page, pageSize: 20, ct);
    }

    public async Task<ContactMessage?> GetMessageByIdAsync(int id, CancellationToken ct = default)
    {
        return await context.ContactMessages.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id, ct);
    }

    public async Task<bool> MarkAsReadAsync(int id, CancellationToken ct = default)
    {
        var updated = await context.ContactMessages
            .Where(m => m.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.IsRead, true), ct);
        return updated > 0;
    }

    public async Task<bool> DeleteMessageAsync(int id, CancellationToken ct = default)
    {
        var message = await context.ContactMessages.FirstOrDefaultAsync(m => m.Id == id, ct);
        if (message == null) return false;

        context.ContactMessages.Remove(message);
        await context.SaveChangesAsync(ct);
        return true;
    }

    public async Task<int> GetUnreadCountAsync(CancellationToken ct = default)
    {
        return await context.ContactMessages.CountAsync(m => !m.IsRead, ct);
    }
}
