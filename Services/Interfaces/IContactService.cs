using ElearningMvc.Common;
using ElearningMvc.Models.Entities;
using ElearningMvc.Models.InputModels;

namespace ElearningMvc.Services.Interfaces;

public interface IContactService
{
    Task<int> SendMessageAsync(ContactMessageInputModel model, CancellationToken ct = default);
    Task<PagedResult<ContactMessage>> GetMessagesPageAsync(int page = 1, CancellationToken ct = default);
    Task<ContactMessage?> GetMessageByIdAsync(int id, CancellationToken ct = default);
    Task<bool> MarkAsReadAsync(int id, CancellationToken ct = default);
    Task<bool> DeleteMessageAsync(int id, CancellationToken ct = default);
    Task<int> GetUnreadCountAsync(CancellationToken ct = default);
}
