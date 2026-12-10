using EtherFlower.Api.Contracts;
using EtherFlower.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EtherFlower.Api.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController(EtherFlowerDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CategoryDto>>> GetAll(CancellationToken ct) =>
        await db.Categories.AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CategoryDto(c.Name, c.Slug, c.Products.Count(p => p.IsActive)))
            .ToListAsync(ct);
}
