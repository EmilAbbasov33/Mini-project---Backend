namespace ElearningMvc.Models.Entities;

/// <summary>Shared base for database entities with an integer primary key.</summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
}
