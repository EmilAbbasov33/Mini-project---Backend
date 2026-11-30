namespace ElearningMvc.Models.Entities;

public class ContactMessage : AuditableEntity
{
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Subject { get; set; } = null!;
    public string Message { get; set; } = null!;
    public bool IsRead { get; set; } = false;

    /// <summary>The signed-in member who sent it; null for visitors (and after the account is deleted).</summary>
    public string? UserId { get; set; }
    public AppUser? AppUser { get; set; }
}
