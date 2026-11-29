using ElearningMvc.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElearningMvc.Data.Configurations;

public class FeatureIconConfiguration : IEntityTypeConfiguration<FeatureIcon>
{
    public void Configure(EntityTypeBuilder<FeatureIcon> entity)
    {
        entity.Property(i => i.Name).IsRequired().HasMaxLength(Lengths.Name);
        entity.Property(i => i.ImageUrl).IsRequired().HasMaxLength(Lengths.Url);
    }
}