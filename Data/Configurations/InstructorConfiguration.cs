using ElearningMvc.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElearningMvc.Data.Configurations;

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
