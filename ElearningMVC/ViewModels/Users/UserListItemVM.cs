using ElearningMvc.Models.Entities;

namespace ElearningMvc.ViewModels.Users;

public class UserListItemVM
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? ProfilePictureUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public IList<string> Roles { get; set; } = new List<string>();

    public AccountState State { get; set; }
    public DateTime? RestrictedUntil { get; set; }
    public string? RestrictionReason { get; set; }
}
