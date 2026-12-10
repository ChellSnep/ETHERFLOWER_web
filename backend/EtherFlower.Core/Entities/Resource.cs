namespace EtherFlower.Core.Entities;

/// <summary>Darmowy materiał PDF. Plik leży na dysku, w bazie są tylko metadane.</summary>
public class Resource
{
    public int Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ResourceType Type { get; set; }
    public string FileName { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string Version { get; set; } = "1.0";
    public bool IsPublished { get; set; } = true;
    public DateTimeOffset PublishedAt { get; set; } = DateTimeOffset.UtcNow;

    public List<ResourceDownload> Downloads { get; set; } = [];
}
