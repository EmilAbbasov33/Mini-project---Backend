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

        // Restrict: categories/instructors that still have courses cannot be deleted.
        entity.HasOne(c => c.Category)
              .WithMany(cat => cat.Courses)
              .HasForeignKey(c => c.CategoryId)
              .OnDelete(DeleteBehavior.Restrict);

        // Many-to-many through the CourseInstructors table. Deleting a course removes its links;
        // an instructor that still teaches a course cannot be deleted.
        entity.HasMany(c => c.Instructors)
              .WithMany(i => i.Courses)
              .UsingEntity<Dictionary<string, object>>(
                  "CourseInstructors",
                  right => right.HasOne<Instructor>().WithMany().HasForeignKey("InstructorId").OnDelete(DeleteBehavior.Restrict),
                  left => left.HasOne<Course>().WithMany().HasForeignKey("CourseId").OnDelete(DeleteBehavior.Cascade),
                  join => join.HasKey("CourseId", "InstructorId"));
    }
}
