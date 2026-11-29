namespace ElearningMvc.Models.Entities;

public class Instructor : AuditableEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Designation { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public string? Bio { get; set; }
    public string? FacebookUrl { get; set; }
    public string? TwitterUrl { get; set; }
    public string? InstagramUrl { get; set; }
    public bool ShowOnHomePage { get; set; } = true;

    public ICollection<Course> Courses { get; set; } = new List<Course>();
}
