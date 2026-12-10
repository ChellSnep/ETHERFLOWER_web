using EtherFlower.Api.Contracts;
using EtherFlower.Core.Entities;
using EtherFlower.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EtherFlower.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController(EtherFlowerDbContext db) : ControllerBase
{
    /// <summary>Katalog z filtrowaniem, sortowaniem i stronicowaniem.</summary>
    [HttpGet]
    public async Task<ActionResult<PagedResult<ProductListItemDto>>> GetAll([FromQuery] ProductQuery query, CancellationToken ct)
    {
        // AsNoTracking: dane tylko do odczytu, EF nie śledzi zmian (szybciej, mniej pamięci).
        var products = db.Products.AsNoTracking().Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(query.Category))
            products = products.Where(p => p.Category.Slug == query.Category);

        if (query.Type is { } type)
            products = products.Where(p => p.Type == type);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            // ILIKE: wyszukiwanie bez rozróżniania wielkości liter (funkcja PostgreSQL).
            var pattern = $"%{EscapeLike(query.Search.Trim())}%";
            products = products.Where(p =>
                EF.Functions.ILike(p.Name, pattern) || EF.Functions.ILike(p.ShortDescription, pattern));
        }

        if (query.MinPrice is { } min)
            products = products.Where(p => p.Price >= min);

        if (query.MaxPrice is { } max)
            products = products.Where(p => p.Price <= max);

        // Drugie kryterium (Id) daje stabilną kolejność, więc strony się nie nakładają.
        products = query.Sort switch
        {
            ProductSort.PriceAsc => products.OrderBy(p => p.Price).ThenBy(p => p.Id),
            ProductSort.PriceDesc => products.OrderByDescending(p => p.Price).ThenBy(p => p.Id),
            ProductSort.Name => products.OrderBy(p => p.Name).ThenBy(p => p.Id),
            _ => products.OrderByDescending(p => p.CreatedAt).ThenBy(p => p.Id)
        };

        var totalCount = await products.CountAsync(ct);

        // Projekcja do DTO: EF pobiera z bazy tylko potrzebne kolumny.
        var items = await products
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(p => new ProductListItemDto(
                p.Slug, p.Name, p.ShortDescription, p.Price, p.Type,
                p.Type == ProductType.Digital || p.Stock > 0,
                p.Category.Name, p.Category.Slug,
                p.Images.OrderBy(i => i.SortOrder).Select(i => i.Url).FirstOrDefault()))
            .ToListAsync(ct);

        var totalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize);
        return new PagedResult<ProductListItemDto>(items, query.Page, query.PageSize, totalCount, totalPages);
    }

    [HttpGet("{slug}")]
    public async Task<ActionResult<ProductDetailDto>> GetBySlug(string slug, CancellationToken ct)
    {
        var product = await db.Products.AsNoTracking()
            .Where(p => p.IsActive && p.Slug == slug)
            .Select(p => new ProductDetailDto(
                p.Slug, p.Name, p.ShortDescription, p.Description, p.Price, p.Type,
                p.Stock, p.Type == ProductType.Digital || p.Stock > 0,
                p.Category.Name, p.Category.Slug,
                p.Images.OrderBy(i => i.SortOrder).Select(i => new ProductImageDto(i.Url, i.AltText)).ToList()))
            .FirstOrDefaultAsync(ct);

        return product is null ? NotFound() : product;
    }

    // W LIKE znaki %, _ i \ mają znaczenie specjalne – użytkownik szukający "50%" nie powinien dostać wszystkiego.
    private static string EscapeLike(string value) =>
        value.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
}
