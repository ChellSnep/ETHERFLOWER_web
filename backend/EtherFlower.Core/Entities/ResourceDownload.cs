namespace EtherFlower.Core.Entities;

public class ResourceDownload
{
    public long Id { get; set; }
    public DateTimeOffset DownloadedAt { get; set; } = DateTimeOffset.UtcNow;

    /// <summary>Kto pobrał plik (null dla niezalogowanych).</summary>
    public string? UserId { get; set; }

    public int ResourceId { get; set; }
    public Resource Resource { get; set; } = null!;
}
