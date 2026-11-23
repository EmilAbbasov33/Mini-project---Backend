using ElearningMvc.Models.Entities;

namespace ElearningMvc.Models.ViewModels;

public class HomeIndexViewModel
{
    public IEnumerable<SliderItem> Sliders { get; set; } = [];
    public IReadOnlyList<FeatureCard> FeatureCards { get; set; } = [];
    public IEnumerable<CategorySummary> Categories { get; set; } = [];
    public IEnumerable<Course> PopularCourses { get; set; } = new List<Course>();
    public IEnumerable<Instructor> Instructors { get; set; } = new List<Instructor>();
    public IEnumerable<Testimonial> Testimonials { get; set; } = new List<Testimonial>();
    public SiteSetting Settings { get; set; } = new();
}
