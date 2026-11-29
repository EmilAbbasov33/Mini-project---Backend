using ElearningMvc.Models.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<AppUser, AppRole, string>(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Instructor> Instructors => Set<Instructor>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Testimonial> Testimonials => Set<Testimonial>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<CourseReview> CourseReviews => Set<CourseReview>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
    public DbSet<SiteSetting> SiteSettings => Set<SiteSetting>();
    public DbSet<SliderItem> SliderItems => Set<SliderItem>();
    public DbSet<FeatureCard> FeatureCards => Set<FeatureCard>();
    public DbSet<FeatureIcon> FeatureIcons => Set<FeatureIcon>();
    public DbSet<AccountRestriction> AccountRestrictions => Set<AccountRestriction>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Picks up every IEntityTypeConfiguration in Data/Configurations.
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
