using ElearningMvc.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElearningMvc.Data.Configurations;

public class AccountRestrictionConfiguration : IEntityTypeConfiguration<AccountRestriction>
{
    public void Configure(EntityTypeBuilder<AccountRestriction> entity)
    {
        // Stored as text so the column stays readable.
        entity.Property(r => r.Type).HasConversion<string>().HasMaxLength(20);
        entity.Property(r => r.Reason).HasMaxLength(300);
        entity.Property(r => r.CreatedByName).IsRequired().HasMaxLength(Lengths.Name);
        entity.Property(r => r.LiftedByName).HasMaxLength(Lengths.Name);

        entity.HasIndex(r => r.UserId);

        entity.HasOne(r => r.User)
              .WithMany()
              .HasForeignKey(r => r.UserId)
              .OnDelete(DeleteBehavior.Cascade);
    }
}