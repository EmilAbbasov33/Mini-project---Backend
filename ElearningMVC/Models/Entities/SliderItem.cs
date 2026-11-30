namespace ElearningMvc.Models.Entities;

public class SliderItem : AuditableEntity
{
    public string Subtitle { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string Text { get; set; } = null!;
    public string ImageUrl { get; set; } = null!;
    public string PrimaryButtonText { get; set; } = null!;
    public string PrimaryButtonUrl { get; set; } = null!;
    public string? SecondaryButtonText { get; set; }
    public string? SecondaryButtonUrl { get; set; }
    public bool SecondaryButtonGuestsOnly { get; set; }
    public int DisplayOrder { get; set; } = 1;
    public bool IsActive { get; set; } = true;
}
