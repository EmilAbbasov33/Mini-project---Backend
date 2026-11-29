using ElearningMvc.Models.Entities;

namespace ElearningMvc.Services.Interfaces;

public interface IContactService
{
    Task<int> SendMessageAsync(ContactVM model, string? userId = null, CancellationToken ct = default);
    Task<ContactMessage?> GetMessageByIdAsync(int id, CancellationToken ct = default);
    Task<bool> MarkAsReadAsync(int id, CancellationToken ct = default);
    Task<OperationResult> DeleteMessageAsync(int id, CancellationToken ct = default);
    Task<int> GetUnreadCountAsync(CancellationToken ct = default);
}
