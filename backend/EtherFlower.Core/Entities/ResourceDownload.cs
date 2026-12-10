namespace EtherFlower.Core.Entities;

public class ResourceDownload
{
    public long Id { get; set; }
    public DateTimeOffset DownloadedAt { get; set; } = DateTimeOffset.UtcNow;

    public int ResourceId { get; set; }
    public Resource Resource { get; set; } = null!;
}
