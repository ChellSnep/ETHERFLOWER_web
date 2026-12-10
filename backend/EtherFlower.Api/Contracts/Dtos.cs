using EtherFlower.Core.Entities;

namespace EtherFlower.Api.Contracts;

public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount, int TotalPages);

// --- Artykuły ---
public record LoreArticleListItemDto(string Slug, string Title, LoreSection Section, string Summary, int SortOrder);

public record LoreArticleDto(string Slug, string Title, LoreSection Section, string Summary, string ContentMd, DateTimeOffset UpdatedAt);

// --- Sklep ---
public record CategoryDto(string Name, string Slug, int ProductCount);

public record ProductListItemDto(
    string Slug, string Name, string ShortDescription, decimal Price, ProductType Type,
    bool InStock, string CategoryName, string CategorySlug, string? ImageUrl);

public record ProductImageDto(string Url, string AltText);

public record ProductDetailDto(
    string Slug, string Name, string ShortDescription, string Description, decimal Price, ProductType Type,
    int Stock, bool InStock, string CategoryName, string CategorySlug, List<ProductImageDto> Images);

// --- Biblioteka ---
public record ResourceDto(
    string Slug, string Title, string Description, ResourceType Type, string Version,
    long FileSizeBytes, DateTimeOffset PublishedAt, bool IsAvailable, int DownloadCount);

/// <summary>Wiersz raportu SQL (nazwy właściwości = aliasy kolumn w zapytaniu).</summary>
public class TopDownloadDto
{
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public long Downloads { get; set; }
}
