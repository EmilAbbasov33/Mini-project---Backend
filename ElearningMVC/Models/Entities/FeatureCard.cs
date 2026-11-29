namespace ElearningMvc.Models.Entities;

public class FeatureCard
{
    public int Id { get; set; }
    public int? FeatureIconId { get; set; }
    public FeatureIcon? FeatureIcon { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public int DisplayOrder { get; set; } = 1;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
