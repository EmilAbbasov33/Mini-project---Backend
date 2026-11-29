namespace ElearningMvc.Models.Entities;

/// <summary>Shared base for entities that record their UTC creation timestamp.</summary>
public abstract class AuditableEntity : BaseEntity
{
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
