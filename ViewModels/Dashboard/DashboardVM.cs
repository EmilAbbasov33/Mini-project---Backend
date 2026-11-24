using ElearningMvc.Models.Entities;

namespace ElearningMvc.ViewModels.Dashboard;

public class DashboardVM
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
