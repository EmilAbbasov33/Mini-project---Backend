namespace ElearningMvc.Models.Entities;

public class FeatureCard : AuditableEntity
{
    public int? FeatureIconId { get; set; }
    public FeatureIcon? FeatureIcon { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public int DisplayOrder { get; set; } = 1;
    public bool IsActive { get; set; } = true;
}
