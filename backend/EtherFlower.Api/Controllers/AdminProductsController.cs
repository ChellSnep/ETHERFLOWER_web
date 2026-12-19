using EtherFlower.Api.Contracts;
using EtherFlower.Api.Extensions;
using EtherFlower.Core;
using EtherFlower.Core.Entities;
using EtherFlower.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EtherFlower.Api.Controllers;

[ApiController]
[Authorize(Roles = Roles.Admin)]
[Route("api/admin/products")]
public class AdminProductsController(EtherFlowerDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<AdminProductListItemDto>>> GetAll(
        [FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = db.Products.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{LikeHelper.Escape(search.Trim())}%";
            query = query.Where(p => EF.Functions.ILike(p.Name, pattern) || EF.Functions.ILike(p.Slug, pattern));
        }

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(p => p.Name).ThenBy(p => p.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(p => new AdminProductListItemDto(p.Id, p.Slug, p.Name, p.Category.Name, p.Price, p.Stock, p.Type, p.IsActive))
            .ToListAsync(ct);

        return new PagedResult<AdminProductListItemDto>(items, page, pageSize, total, (int)Math.Ceiling(total / (double)pageSize));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AdminProductDto>> GetById(int id, CancellationToken ct)
    {
        var dto = await LoadDtoAsync(id, ct);
        return dto is null ? NotFound() : dto;
    }

    [HttpPost]
    public async Task<ActionResult<AdminProductDto>> Create(AdminProductRequest request, CancellationToken ct)
    {
        if (await ValidateAsync(request, excludeId: null, ct) is { } problem) return problem;

        var product = new Product();
        Apply(product, request);
        db.Products.Add(product);
        await db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = product.Id }, await LoadDtoAsync(product.Id, ct));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<AdminProductDto>> Update(int id, AdminProductRequest request, CancellationToken ct)
    {
        var product = await db.Products.Include(p => p.Images).FirstOrDefaultAsync(p => p.Id == id, ct);
        if (product is null) return NotFound();

        if (await ValidateAsync(request, excludeId: id, ct) is { } problem) return problem;

        // Blokowanie optymistyczne: UPDATE ... WHERE xmin = <wersja z otwarcia formularza>.
        // Jeśli w międzyczasie ktoś zmienił produkt (np. klient kupił sztukę), zapis zakończy się konfliktem.
        if (request.Version is { } version)
            db.Entry(product).Property(p => p.Version).OriginalValue = version;

        Apply(product, request);

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Problem(
                title: "Ten produkt został w międzyczasie zmieniony (np. przez zakup w sklepie). Odśwież stronę i spróbuj ponownie.",
                statusCode: StatusCodes.Status409Conflict);
        }

        return await LoadDtoAsync(id, ct) ?? throw new InvalidOperationException();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var product = await db.Products.FindAsync([id], ct);
        if (product is null) return NotFound();

        // Relacja order_items → products ma ON DELETE RESTRICT, więc sprawdzamy to wcześniej i podajemy czytelny powód.
        if (await db.OrderItems.AnyAsync(i => i.ProductId == id, ct))
            return Problem(
                title: "Ten produkt występuje w zamówieniach, więc nie można go usunąć. Dezaktywuj go zamiast tego.",
                statusCode: StatusCodes.Status409Conflict);

        db.Products.Remove(product); // zdjęcia znikają razem z produktem (ON DELETE CASCADE)
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    private async Task<ActionResult?> ValidateAsync(AdminProductRequest request, int? excludeId, CancellationToken ct)
    {
        if (!await db.Categories.AnyAsync(c => c.Id == request.CategoryId, ct))
            return Problem(title: "Wybrana kategoria nie istnieje.", statusCode: StatusCodes.Status400BadRequest);

        if (await db.Products.AnyAsync(p => p.Slug == request.Slug && p.Id != excludeId, ct))
            return Problem(title: "Produkt o takim adresie (slug) już istnieje.", statusCode: StatusCodes.Status409Conflict);

        return null;
    }

    private static void Apply(Product product, AdminProductRequest request)
    {
        product.Slug = request.Slug;
        product.Name = request.Name.Trim();
        product.ShortDescription = request.ShortDescription.Trim();
        product.Description = request.Description.Trim();
        product.Price = request.Price;
        product.Stock = request.Stock;
        product.Type = request.Type;
        product.IsActive = request.IsActive;
        product.CategoryId = request.CategoryId;

        // Lista zdjęć jest zastępowana w całości; usunięte z kolekcji wiersze EF kasuje z bazy.
        product.Images.Clear();
        for (var i = 0; i < request.Images.Count; i++)
        {
            var image = request.Images[i];
            product.Images.Add(new ProductImage { Url = image.Url.Trim(), AltText = image.AltText.Trim(), SortOrder = i });
        }
    }

    private Task<AdminProductDto?> LoadDtoAsync(int id, CancellationToken ct) =>
        db.Products.AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new AdminProductDto(
                p.Id, p.Slug, p.Name, p.ShortDescription, p.Description, p.Price, p.Stock, p.Type, p.IsActive,
                p.CategoryId, p.Category.Name,
                p.Images.OrderBy(i => i.SortOrder).Select(i => new ProductImageDto(i.Url, i.AltText)).ToList(),
                p.Version))
            .FirstOrDefaultAsync(ct);
}
