using ElearningMvc.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElearningMvc.Data.Configurations;

public class FeatureCardConfiguration : IEntityTypeConfiguration<FeatureCard>
{
    public void Configure(EntityTypeBuilder<FeatureCard> entity)
    {
        entity.Property(f => f.IconClass).HasMaxLength(50);
        entity.Property(f => f.Title).HasMaxLength(Lengths.Name);
        entity.Property(f => f.Text).HasMaxLength(300);
    }
}
