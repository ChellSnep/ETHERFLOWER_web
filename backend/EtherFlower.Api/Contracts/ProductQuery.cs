using System.ComponentModel.DataAnnotations;
using EtherFlower.Core.Entities;

namespace EtherFlower.Api.Contracts;

public enum ProductSort { Newest, PriceAsc, PriceDesc, Name }

/// <summary>Parametry GET /api/products, np. ?category=kosci&amp;sort=PriceAsc&amp;page=2</summary>
public class ProductQuery
{
    public string? Category { get; set; }
    public ProductType? Type { get; set; }
    public string? Search { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public ProductSort Sort { get; set; } = ProductSort.Newest;

    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 50)]
    public int PageSize { get; set; } = 12;
}
