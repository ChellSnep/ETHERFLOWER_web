using EtherFlower.Api.Contracts;
using EtherFlower.Core;
using EtherFlower.Core.Entities;
using EtherFlower.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EtherFlower.Api.Controllers;

[ApiController]
[Authorize(Roles = Roles.Admin)]
[Route("api/admin/lore")]
public class AdminLoreController(EtherFlowerDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<AdminLoreListItemDto>>> GetAll(CancellationToken ct) =>
        await db.LoreArticles.AsNoTracking()
            .OrderBy(a => a.Section).ThenBy(a => a.SortOrder)
            .Select(a => new AdminLoreListItemDto(a.Id, a.Slug, a.Title, a.Section, a.SortOrder, a.UpdatedAt))
            .ToListAsync(ct);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AdminLoreDto>> GetById(int id, CancellationToken ct)
    {
        var article = await db.LoreArticles.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id, ct);
        return article is null ? NotFound() : ToDto(article);
    }

    [HttpPost]
    public async Task<ActionResult<AdminLoreDto>> Create(AdminLoreRequest request, CancellationToken ct)
    {
        if (await db.LoreArticles.AnyAsync(a => a.Slug == request.Slug, ct))
            return Problem(title: "Artykuł o takim adresie (slug) już istnieje.", statusCode: StatusCodes.Status409Conflict);

        var article = new LoreArticle();
        Apply(article, request);
        db.LoreArticles.Add(article);
        await db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = article.Id }, ToDto(article));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<AdminLoreDto>> Update(int id, AdminLoreRequest request, CancellationToken ct)
    {
        var article = await db.LoreArticles.FindAsync([id], ct);
        if (article is null) return NotFound();

        if (await db.LoreArticles.AnyAsync(a => a.Slug == request.Slug && a.Id != id, ct))
            return Problem(title: "Artykuł o takim adresie (slug) już istnieje.", statusCode: StatusCodes.Status409Conflict);

        Apply(article, request);
        await db.SaveChangesAsync(ct);
        return ToDto(article);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var article = await db.LoreArticles.FindAsync([id], ct);
        if (article is null) return NotFound();

        db.LoreArticles.Remove(article);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    private static void Apply(LoreArticle article, AdminLoreRequest request)
    {
        article.Slug = request.Slug;
        article.Title = request.Title.Trim();
        article.Section = request.Section;
        article.Summary = request.Summary.Trim();
        article.ContentMd = request.ContentMd;
        article.SortOrder = request.SortOrder;
        article.UpdatedAt = DateTimeOffset.UtcNow;
    }

    private static AdminLoreDto ToDto(LoreArticle a) =>
        new(a.Id, a.Slug, a.Title, a.Section, a.Summary, a.ContentMd, a.SortOrder, a.UpdatedAt);
}
