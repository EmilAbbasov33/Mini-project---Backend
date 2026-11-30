using ElearningMvc.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElearningMvc.Data.Configurations;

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

        // Deleting an instructor keeps the enrollment; it only loses the chosen instructor.
        entity.HasOne(e => e.Instructor)
              .WithMany()
              .HasForeignKey(e => e.InstructorId)
              .OnDelete(DeleteBehavior.SetNull);
    }
}
