using EtherFlower.Api.Contracts;
using EtherFlower.Core.Entities;
using EtherFlower.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EtherFlower.Api.Controllers;

[ApiController]
[Route("api/lore")]
public class LoreController(EtherFlowerDbContext db) : ControllerBase
{
    /// <summary>Lista artykułów, opcjonalnie z jednej sekcji: ?section=World|Rules|Classes</summary>
    [HttpGet]
    public async Task<ActionResult<List<LoreArticleListItemDto>>> GetAll([FromQuery] LoreSection? section, CancellationToken ct)
    {
        var articles = db.LoreArticles.AsNoTracking().AsQueryable();
        if (section is { } s)
            articles = articles.Where(a => a.Section == s);

        return await articles
            .OrderBy(a => a.Section).ThenBy(a => a.SortOrder)
            .Select(a => new LoreArticleListItemDto(a.Slug, a.Title, a.Section, a.Summary, a.SortOrder))
            .ToListAsync(ct);
    }

    [HttpGet("{slug}")]
    public async Task<ActionResult<LoreArticleDto>> GetBySlug(string slug, CancellationToken ct)
    {
        var article = await db.LoreArticles.AsNoTracking()
            .Where(a => a.Slug == slug)
            .Select(a => new LoreArticleDto(a.Slug, a.Title, a.Section, a.Summary, a.ContentMd, a.UpdatedAt))
            .FirstOrDefaultAsync(ct);

        return article is null ? NotFound() : article;
    }
}
