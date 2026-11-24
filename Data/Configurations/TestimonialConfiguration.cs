using ElearningMvc.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElearningMvc.Data.Configurations;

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
