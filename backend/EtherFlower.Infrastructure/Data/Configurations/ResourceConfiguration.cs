using EtherFlower.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EtherFlower.Infrastructure.Data.Configurations;

public class ResourceConfiguration : IEntityTypeConfiguration<Resource>
{
    public void Configure(EntityTypeBuilder<Resource> b)
    {
        b.ToTable(t => t.HasCheckConstraint("CK_resources_file_size_bytes", "file_size_bytes >= 0"));

        b.Property(r => r.Slug).HasMaxLength(120);
        b.HasIndex(r => r.Slug).IsUnique();
        b.Property(r => r.Title).HasMaxLength(200);
        b.Property(r => r.Type).HasConversion<string>().HasMaxLength(30);
        b.Property(r => r.FileName).HasMaxLength(260);
        b.Property(r => r.Version).HasMaxLength(20);
    }
}
