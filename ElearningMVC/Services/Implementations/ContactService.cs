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
}
