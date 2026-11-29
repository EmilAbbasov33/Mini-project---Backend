using ElearningMvc.Models.Entities;

namespace ElearningMvc.Services.Interfaces;

public interface IContactService
{
    Task<int> SendMessageAsync(ContactVM model, string? userId = null, CancellationToken ct = default);
    Task<ContactMessage?> GetMessageByIdAsync(int id, CancellationToken ct = default);
    Task<bool> MarkAsReadAsync(int id, CancellationToken ct = default);
    Task<OperationResult> DeleteMessageAsync(int id, CancellationToken ct = default);
    Task<int> GetUnreadCountAsync(CancellationToken ct = default);

    /// <summary>The admin inbox: one page of messages and the counters; an opened unread message is marked as read.</summary>
    Task<AdminMessagesInboxVM> GetInboxAsync(int? selectedId, string? filter, int page, CancellationToken ct = default);
}
