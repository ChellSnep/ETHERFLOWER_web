using EtherFlower.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EtherFlower.Infrastructure.Data.Configurations;

public class ResourceDownloadConfiguration : IEntityTypeConfiguration<ResourceDownload>
{
    public void Configure(EntityTypeBuilder<ResourceDownload> b)
    {
        b.HasOne(d => d.Resource)
            .WithMany(r => r.Downloads)
            .HasForeignKey(d => d.ResourceId)
            .OnDelete(DeleteBehavior.Cascade);

        // Pod statystyki: pobrania danego materiału w zadanym okresie.
        b.HasIndex(d => new { d.ResourceId, d.DownloadedAt });
    }
}
