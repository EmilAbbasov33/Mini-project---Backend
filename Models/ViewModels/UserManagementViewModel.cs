using ElearningMvc.Models.Entities;

namespace ElearningMvc.Models.ViewModels;

public class UserManagementViewModel
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public IList<string> Roles { get; set; } = new List<string>();
}

public class DashboardViewModel
{
    public int TotalCourses { get; set; }
    public int TotalCategories { get; set; }
    public int TotalInstructors { get; set; }
    public int TotalStudents { get; set; }
    public int TotalEnrollments { get; set; }
    public int UnreadMessages { get; set; }
    public IEnumerable<Enrollment> RecentEnrollments { get; set; } = new List<Enrollment>();
    public IEnumerable<ContactMessage> RecentMessages { get; set; } = new List<ContactMessage>();
}
