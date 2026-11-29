using ElearningMvc.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElearningMvc.Data.Configurations;

public class CourseReviewConfiguration : IEntityTypeConfiguration<CourseReview>
{
    public void Configure(EntityTypeBuilder<CourseReview> entity)
    {
        entity.Property(r => r.Comment).HasMaxLength(Lengths.Text);

        // The database rejects an out-of-range rating even if a code path forgets to validate it.
        entity.ToTable(t => t.HasCheckConstraint("CK_CourseReviews_Rating", "[Rating] BETWEEN 1 AND 5"));

        // One review per user per course; submitting again edits it.
        entity.HasIndex(r => new { r.CourseId, r.AppUserId }).IsUnique();

        // Moderation list: pending/approved, newest first.
        entity.HasIndex(r => new { r.IsApproved, r.SubmittedAt });

        entity.HasOne(r => r.Course)
              .WithMany(c => c.Reviews)
              .HasForeignKey(r => r.CourseId)
              .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(r => r.AppUser)
              .WithMany()
              .HasForeignKey(r => r.AppUserId)
              .OnDelete(DeleteBehavior.Cascade);
    }
}
