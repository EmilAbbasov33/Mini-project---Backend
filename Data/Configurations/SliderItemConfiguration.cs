using ElearningMvc.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElearningMvc.Data.Configurations;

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
