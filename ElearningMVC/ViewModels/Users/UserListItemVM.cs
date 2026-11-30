using ElearningMvc.Models.Entities;

namespace ElearningMvc.ViewModels.Users;

public class UserListItemVM
{
    public string Id { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? ProfilePictureUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public IList<string> Roles { get; set; } = new List<string>();

    public AccountState State { get; set; }
    public DateTime? RestrictedUntil { get; set; }
    public string? RestrictionReason { get; set; }
}
