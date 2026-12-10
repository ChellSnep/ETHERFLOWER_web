using EtherFlower.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EtherFlower.Infrastructure.Data.Configurations;

public class LoreArticleConfiguration : IEntityTypeConfiguration<LoreArticle>
{
    public void Configure(EntityTypeBuilder<LoreArticle> b)
    {
        b.Property(a => a.Slug).HasMaxLength(120);
        b.HasIndex(a => a.Slug).IsUnique();
        b.Property(a => a.Title).HasMaxLength(200);
        b.Property(a => a.Summary).HasMaxLength(500);
        b.Property(a => a.Section).HasConversion<string>().HasMaxLength(20);
        b.HasIndex(a => new { a.Section, a.SortOrder });
    }
}
