namespace ElearningMvc.Models.Entities;

/// <summary>An uploaded image that feature cards can use as their icon.</summary>
public class FeatureIcon : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}