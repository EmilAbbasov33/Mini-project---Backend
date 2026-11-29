using ElearningMvc.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElearningMvc.Data.Configurations;

public class ContactMessageConfiguration : IEntityTypeConfiguration<ContactMessage>
{
    public void Configure(EntityTypeBuilder<ContactMessage> entity)
    {
        entity.Property(m => m.Name).HasMaxLength(Lengths.Name);
        entity.Property(m => m.Email).HasMaxLength(256);
        entity.Property(m => m.Subject).HasMaxLength(150);
        entity.Property(m => m.Message).HasMaxLength(Lengths.LongText);

        entity.HasOne(m => m.AppUser)
            .WithMany()
            .HasForeignKey(m => m.UserId)
            .OnDelete(DeleteBehavior.SetNull);
        entity.HasIndex(m => m.UserId);
    }
}
