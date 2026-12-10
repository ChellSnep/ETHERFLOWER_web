namespace EtherFlower.Core.Entities;

/// <summary>Artykuł wizytówki: opis świata, zasad lub klimatu.</summary>
public class LoreArticle
{
    public int Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public LoreSection Section { get; set; }
    public string Summary { get; set; } = string.Empty;
    public string ContentMd { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}
