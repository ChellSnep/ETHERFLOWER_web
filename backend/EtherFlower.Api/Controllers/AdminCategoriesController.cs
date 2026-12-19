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
[Route("api/admin/categories")]
public class AdminCategoriesController(EtherFlowerDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<AdminCategoryDto>>> GetAll(CancellationToken ct) =>
        await db.Categories.AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new AdminCategoryDto(c.Id, c.Name, c.Slug, c.Products.Count))
            .ToListAsync(ct);

    [HttpPost]
    public async Task<ActionResult<AdminCategoryDto>> Create(AdminCategoryRequest request, CancellationToken ct)
    {
        if (await db.Categories.AnyAsync(c => c.Slug == request.Slug, ct))
            return Problem(title: "Kategoria o takim adresie (slug) już istnieje.", statusCode: StatusCodes.Status409Conflict);

        var category = new Category { Name = request.Name.Trim(), Slug = request.Slug };
        db.Categories.Add(category);
        await db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetAll), new AdminCategoryDto(category.Id, category.Name, category.Slug, 0));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<AdminCategoryDto>> Update(int id, AdminCategoryRequest request, CancellationToken ct)
    {
        var category = await db.Categories.FindAsync([id], ct);
        if (category is null) return NotFound();

        if (await db.Categories.AnyAsync(c => c.Slug == request.Slug && c.Id != id, ct))
            return Problem(title: "Kategoria o takim adresie (slug) już istnieje.", statusCode: StatusCodes.Status409Conflict);

        category.Name = request.Name.Trim();
        category.Slug = request.Slug;
        await db.SaveChangesAsync(ct);

        return new AdminCategoryDto(category.Id, category.Name, category.Slug,
            await db.Products.CountAsync(p => p.CategoryId == id, ct));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var category = await db.Categories.FindAsync([id], ct);
        if (category is null) return NotFound();

        if (await db.Products.AnyAsync(p => p.CategoryId == id, ct))
            return Problem(title: "Kategoria zawiera produkty. Przenieś je lub usuń, zanim usuniesz kategorię.",
                statusCode: StatusCodes.Status409Conflict);

        db.Categories.Remove(category);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }
}
