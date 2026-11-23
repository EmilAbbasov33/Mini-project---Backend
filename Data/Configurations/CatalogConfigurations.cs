using ElearningMvc.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElearningMvc.Data.Configurations;

// Column lengths mirror the [StringLength] limits on the matching input models.
internal static class Lengths
{
    public const int Name = 100;
    public const int Title = 200;
    public const int Url = 500;
    public const int Text = 1000;
    public const int LongText = 2000;
}

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> entity)
    {
        entity.Property(c => c.Name).HasMaxLength(Lengths.Name);
        entity.Property(c => c.Description).HasMaxLength(Lengths.Text);
    }
}

public class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
{
    public void Configure(EntityTypeBuilder<Instructor> entity)
    {
        entity.Property(i => i.FullName).HasMaxLength(Lengths.Name);
        entity.Property(i => i.Designation).HasMaxLength(Lengths.Name);
        entity.Property(i => i.Bio).HasMaxLength(Lengths.LongText);
        entity.Property(i => i.ImageUrl).HasMaxLength(Lengths.Url);
        entity.Property(i => i.FacebookUrl).HasMaxLength(Lengths.Url);
        entity.Property(i => i.TwitterUrl).HasMaxLength(Lengths.Url);
        entity.Property(i => i.InstagramUrl).HasMaxLength(Lengths.Url);
    }
}

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> entity)
    {
        entity.Property(c => c.Title).HasMaxLength(Lengths.Title);
        entity.Property(c => c.ImageUrl).HasMaxLength(Lengths.Url);
        entity.Property(c => c.Price).HasPrecision(18, 2);
        entity.Property(c => c.Format).HasMaxLength(50);
        entity.Property(c => c.AccessText).HasMaxLength(200);

        // Restrict: categories/instructors that still have courses cannot be deleted.
        entity.HasOne(c => c.Category)
              .WithMany(cat => cat.Courses)
              .HasForeignKey(c => c.CategoryId)
              .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(c => c.Instructor)
              .WithMany(i => i.Courses)
              .HasForeignKey(c => c.InstructorId)
              .OnDelete(DeleteBehavior.Restrict);
    }
}

public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
{
    public void Configure(EntityTypeBuilder<Enrollment> entity)
    {
        // Stored as text so existing "Active" rows stay valid and the column stays readable.
        entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(20);

        // A user can be enrolled in a given course only once.
        entity.HasIndex(e => new { e.CourseId, e.AppUserId }).IsUnique();

        entity.HasOne(e => e.Course)
              .WithMany(c => c.Enrollments)
              .HasForeignKey(e => e.CourseId)
              .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(e => e.AppUser)
              .WithMany(u => u.Enrollments)
              .HasForeignKey(e => e.AppUserId)
              .OnDelete(DeleteBehavior.Cascade);
    }
}

public class TestimonialConfiguration : IEntityTypeConfiguration<Testimonial>
{
    public void Configure(EntityTypeBuilder<Testimonial> entity)
    {
        entity.Property(t => t.ClientName).HasMaxLength(Lengths.Name);
        entity.Property(t => t.Profession).HasMaxLength(Lengths.Name);
        entity.Property(t => t.Comment).HasMaxLength(Lengths.Text);
        entity.Property(t => t.ImageUrl).HasMaxLength(Lengths.Url);
    }
}

public class ContactMessageConfiguration : IEntityTypeConfiguration<ContactMessage>
{
    public void Configure(EntityTypeBuilder<ContactMessage> entity)
    {
        entity.Property(m => m.Name).HasMaxLength(Lengths.Name);
        entity.Property(m => m.Email).HasMaxLength(256);
        entity.Property(m => m.Subject).HasMaxLength(150);
        entity.Property(m => m.Message).HasMaxLength(Lengths.LongText);
    }
}

public class IdentityConfiguration : IEntityTypeConfiguration<AppUser>, IEntityTypeConfiguration<AppRole>
{
    public void Configure(EntityTypeBuilder<AppUser> entity)
    {
        entity.Property(u => u.FullName).HasMaxLength(Lengths.Name);
        entity.Property(u => u.ProfilePictureUrl).HasMaxLength(Lengths.Url);
    }

    public void Configure(EntityTypeBuilder<AppRole> entity)
    {
        entity.Property(r => r.Description).HasMaxLength(Lengths.Text);
    }
}

public class SiteSettingConfiguration : IEntityTypeConfiguration<SiteSetting>
{
    public void Configure(EntityTypeBuilder<SiteSetting> entity)
    {
        entity.Property(s => s.Address).HasMaxLength(Lengths.Title);
        entity.Property(s => s.Phone).HasMaxLength(50);
        entity.Property(s => s.Email).HasMaxLength(Lengths.Name);
        entity.Property(s => s.TwitterUrl).HasMaxLength(Lengths.Url);
        entity.Property(s => s.FacebookUrl).HasMaxLength(Lengths.Url);
        entity.Property(s => s.YoutubeUrl).HasMaxLength(Lengths.Url);
        entity.Property(s => s.LinkedinUrl).HasMaxLength(Lengths.Url);
        entity.Property(s => s.CopyrightHolder).HasMaxLength(Lengths.Name);
        entity.Property(s => s.CopyrightText).HasMaxLength(Lengths.Title);
        entity.Property(s => s.NewsletterText).HasMaxLength(Lengths.Url);
        entity.Property(s => s.AboutTitle).HasMaxLength(Lengths.Title);
        entity.Property(s => s.AboutText).HasMaxLength(Lengths.LongText);
        entity.Property(s => s.AboutImageUrl).HasMaxLength(Lengths.Url);
        entity.Property(s => s.AboutPoints).HasMaxLength(Lengths.LongText);
    }
}

public class SliderItemConfiguration : IEntityTypeConfiguration<SliderItem>
{
    public void Configure(EntityTypeBuilder<SliderItem> entity)
    {
        entity.Property(s => s.Subtitle).HasMaxLength(Lengths.Name);
        entity.Property(s => s.Title).HasMaxLength(Lengths.Title);
        entity.Property(s => s.Text).HasMaxLength(Lengths.Url);
        entity.Property(s => s.ImageUrl).HasMaxLength(Lengths.Url);
        entity.Property(s => s.PrimaryButtonText).HasMaxLength(Lengths.Name);
        entity.Property(s => s.PrimaryButtonUrl).HasMaxLength(Lengths.Url);
        entity.Property(s => s.SecondaryButtonText).HasMaxLength(Lengths.Name);
        entity.Property(s => s.SecondaryButtonUrl).HasMaxLength(Lengths.Url);
    }
}

public class FeatureCardConfiguration : IEntityTypeConfiguration<FeatureCard>
{
    public void Configure(EntityTypeBuilder<FeatureCard> entity)
    {
        entity.Property(f => f.IconClass).HasMaxLength(50);
        entity.Property(f => f.Title).HasMaxLength(Lengths.Name);
        entity.Property(f => f.Text).HasMaxLength(300);
    }
}
