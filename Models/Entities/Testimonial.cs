namespace ElearningMvc.Models.Entities;

public class Testimonial
{
    public int Id { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string Profession { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public double Rating { get; set; } = 5.0;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
