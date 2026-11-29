namespace ElearningMvc.Models.Entities;

public class ContactMessage
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>The signed-in member who sent it; null for visitors (and after the account is deleted).</summary>
    public string? UserId { get; set; }
    public AppUser? AppUser { get; set; }
}
