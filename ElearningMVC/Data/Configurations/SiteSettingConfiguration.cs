using ElearningMvc.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElearningMvc.Data.Configurations;

public class SiteSettingConfiguration : IEntityTypeConfiguration<SiteSetting>
{
    public void Configure(EntityTypeBuilder<SiteSetting> entity)
    {
        entity.Property(s => s.Address).HasMaxLength(Lengths.Title);
        entity.Property(s => s.Phone).HasMaxLength(50);
        entity.Property(s => s.Email).HasMaxLength(Lengths.Name);
        entity.Property(s => s.TwitterUrl).HasMaxLength(Lengths.Url);
        entity.Property(s => s.FacebookUrl).HasMaxLength(Lengths.Url);
        entity.Property(s => s.YoutubeUrl).HasMaxLength(Lengths.Url);
        entity.Property(s => s.LinkedinUrl).HasMaxLength(Lengths.Url);
        entity.Property(s => s.CopyrightHolder).HasMaxLength(Lengths.Name);
        entity.Property(s => s.CopyrightText).HasMaxLength(Lengths.Title);
        entity.Property(s => s.NewsletterText).HasMaxLength(Lengths.Url);
        entity.Property(s => s.AboutTitle).HasMaxLength(Lengths.Title);
        entity.Property(s => s.AboutText).HasMaxLength(Lengths.LongText);
        entity.Property(s => s.AboutImageUrl).HasMaxLength(Lengths.Url);
        entity.Property(s => s.AboutPoints).HasMaxLength(Lengths.LongText);
    }
}
