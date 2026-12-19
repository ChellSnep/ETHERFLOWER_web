using System.ComponentModel.DataAnnotations;
using EtherFlower.Core.Entities;

namespace EtherFlower.Api.Contracts;

public static class SlugPattern
{
    public const string Regex = "^[a-z0-9]+(-[a-z0-9]+)*$";
    public const string Message = "Adres (slug) może zawierać tylko małe litery bez polskich znaków, cyfry i myślniki, np. moj-produkt.";
}

// ---------- Produkty ----------
public class AdminImageRequest
{
    [Required, StringLength(500)] public string Url { get; set; } = string.Empty;
    [StringLength(200)] public string AltText { get; set; } = string.Empty;
}

public class AdminProductRequest
{
    [Required, StringLength(120), RegularExpression(SlugPattern.Regex, ErrorMessage = SlugPattern.Message)]
    public string Slug { get; set; } = string.Empty;

    [Required, StringLength(200)] public string Name { get; set; } = string.Empty;
    [Required, StringLength(500)] public string ShortDescription { get; set; } = string.Empty;
    [Required] public string Description { get; set; } = string.Empty;

    [Range(0, 99999999.99)] public decimal Price { get; set; }
    [Range(0, 1000000)] public int Stock { get; set; }
    public ProductType Type { get; set; }
    public bool IsActive { get; set; } = true;
    public int CategoryId { get; set; }
    public List<AdminImageRequest> Images { get; set; } = [];

    /// <summary>Wersja wiersza (xmin) odczytana przy otwarciu formularza – wykrywa równoczesną zmianę.</summary>
    public uint? Version { get; set; }
}

public record AdminProductListItemDto(
    int Id, string Slug, string Name, string CategoryName, decimal Price, int Stock, ProductType Type, bool IsActive);

public record AdminProductDto(
    int Id, string Slug, string Name, string ShortDescription, string Description, decimal Price, int Stock,
    ProductType Type, bool IsActive, int CategoryId, string CategoryName, List<ProductImageDto> Images, uint Version);

// ---------- Kategorie ----------
public class AdminCategoryRequest
{
    [Required, StringLength(100)] public string Name { get; set; } = string.Empty;

    [Required, StringLength(100), RegularExpression(SlugPattern.Regex, ErrorMessage = SlugPattern.Message)]
    public string Slug { get; set; } = string.Empty;
}

public record AdminCategoryDto(int Id, string Name, string Slug, int ProductCount);

// ---------- Artykuły ----------
public class AdminLoreRequest
{
    [Required, StringLength(120), RegularExpression(SlugPattern.Regex, ErrorMessage = SlugPattern.Message)]
    public string Slug { get; set; } = string.Empty;

    [Required, StringLength(200)] public string Title { get; set; } = string.Empty;
    public LoreSection Section { get; set; }
    [Required, StringLength(500)] public string Summary { get; set; } = string.Empty;
    [Required] public string ContentMd { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}

public record AdminLoreListItemDto(int Id, string Slug, string Title, LoreSection Section, int SortOrder, DateTimeOffset UpdatedAt);

public record AdminLoreDto(
    int Id, string Slug, string Title, LoreSection Section, string Summary, string ContentMd, int SortOrder, DateTimeOffset UpdatedAt);

// ---------- Materiały PDF (multipart/form-data) ----------
public class AdminResourceRequest
{
    [Required, StringLength(120), RegularExpression(SlugPattern.Regex, ErrorMessage = SlugPattern.Message)]
    public string Slug { get; set; } = string.Empty;

    [Required, StringLength(200)] public string Title { get; set; } = string.Empty;
    [Required] public string Description { get; set; } = string.Empty;
    public ResourceType Type { get; set; }
    [Required, StringLength(20)] public string Version { get; set; } = "1.0";
    public bool IsPublished { get; set; } = true;

    /// <summary>Plik PDF – wymagany przy tworzeniu, opcjonalny przy edycji (podmienia istniejący).</summary>
    public IFormFile? File { get; set; }
}

public record AdminResourceDto(
    int Id, string Slug, string Title, string Description, ResourceType Type, string FileName, long FileSizeBytes,
    string Version, bool IsPublished, DateTimeOffset PublishedAt, int DownloadCount, bool FileAvailable);

// ---------- Zamówienia ----------
public record AdminOrderListItemDto(
    int Id, string Email, string CustomerName, OrderStatus Status, decimal Total, DateTimeOffset CreatedAt,
    int ItemCount, bool HasAccount);

public class ChangeOrderStatusRequest
{
    public OrderStatus Status { get; set; }
}

// ---------- Pulpit ----------
public record LowStockDto(int Id, string Name, int Stock);

public record AdminDashboardDto(
    int OrdersTotal, Dictionary<string, int> OrdersByStatus, decimal Revenue,
    int ActiveProducts, int Users, int Downloads, List<LowStockDto> LowStock);
