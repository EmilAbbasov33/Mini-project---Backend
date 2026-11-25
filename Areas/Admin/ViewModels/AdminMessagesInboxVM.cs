using ElearningMvc.Models.Entities;

namespace ElearningMvc.Areas.Admin.ViewModels;

public sealed class AdminMessagesInboxVM
{
    public PagedResult<ContactMessage> Messages { get; init; } = null!;
    public ContactMessage? SelectedMessage { get; init; }
    public string Filter { get; init; } = "all";
    public int AllCount { get; init; }
    public int UnreadCount { get; init; }
}
