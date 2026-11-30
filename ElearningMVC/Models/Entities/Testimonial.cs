namespace ElearningMvc.Models.Entities;

public class Testimonial : BaseEntity
{
    public string ClientName { get; set; } = null!;
    public string Profession { get; set; } = null!;
    public string Comment { get; set; } = null!;
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
