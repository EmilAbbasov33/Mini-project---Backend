namespace ElearningMvc.Models.Entities;

public class Course
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int DurationHours { get; set; }
    public string? ImageUrl { get; set; }
    public double Rating { get; set; } = 5.0;
    public int StudentCount { get; set; } = 0;
    public bool IsPopular { get; set; } = true;
    public bool IsPublished { get; set; } = true;
    public bool HasCertificate { get; set; } = true;
    public string Format { get; set; } = "Onlayn";
    public string AccessText { get; set; } = "Tam kurs və ömürlük giriş";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public int InstructorId { get; set; }
    public Instructor? Instructor { get; set; }

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
