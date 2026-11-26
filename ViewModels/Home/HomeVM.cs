using ElearningMvc.Models.Entities;

namespace ElearningMvc.ViewModels.Home;

public class HomeVM
{
    public IEnumerable<SliderItem> Sliders { get; set; } = [];
    public IReadOnlyList<FeatureCard> FeatureCards { get; set; } = [];
    public IEnumerable<CategoryListItemVM> Categories { get; set; } = [];
    public IEnumerable<Course> PopularCourses { get; set; } = new List<Course>();
    public SiteSetting Settings { get; set; } = new();
}
