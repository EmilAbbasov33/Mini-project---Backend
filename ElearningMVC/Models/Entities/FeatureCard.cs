namespace ElearningMvc.Models.Entities;

public class FeatureCard : AuditableEntity
{
    public int? FeatureIconId { get; set; }
    public FeatureIcon? FeatureIcon { get; set; }
    public string Title { get; set; } = null!;
    public string Text { get; set; } = null!;
    public int DisplayOrder { get; set; } = 1;
    public bool IsActive { get; set; } = true;
}
