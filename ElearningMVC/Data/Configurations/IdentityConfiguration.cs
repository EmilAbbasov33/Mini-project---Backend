using ElearningMvc.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElearningMvc.Data.Configurations;

public class IdentityConfiguration : IEntityTypeConfiguration<AppUser>, IEntityTypeConfiguration<AppRole>
{
    public void Configure(EntityTypeBuilder<AppUser> entity)
    {
        entity.Property(u => u.FullName).HasMaxLength(Lengths.Name);
        entity.Property(u => u.ProfilePictureUrl).HasMaxLength(Lengths.Url);
        entity.Property(u => u.JobTitle).HasMaxLength(Lengths.Name);
    }

    public void Configure(EntityTypeBuilder<AppRole> entity)
    {
        entity.Property(r => r.Description).HasMaxLength(Lengths.Text);
    }
}
