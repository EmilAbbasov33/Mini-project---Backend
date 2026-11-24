using ElearningMvc.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElearningMvc.Data.Configurations;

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
