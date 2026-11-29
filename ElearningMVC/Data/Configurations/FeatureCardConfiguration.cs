using ElearningMvc.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElearningMvc.Data.Configurations;

public class FeatureCardConfiguration : IEntityTypeConfiguration<FeatureCard>
{
    public void Configure(EntityTypeBuilder<FeatureCard> entity)
    {
        // An icon that is still used by a card cannot be deleted from the library.
        entity.HasOne(f => f.FeatureIcon).WithMany().HasForeignKey(f => f.FeatureIconId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(f => f.Title).HasMaxLength(Lengths.Name);
        entity.Property(f => f.Text).HasMaxLength(300);
    }
}
