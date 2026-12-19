using EtherFlower.Api.Contracts;
using EtherFlower.Api.Storage;
using EtherFlower.Core;
using EtherFlower.Core.Entities;
using EtherFlower.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EtherFlower.Api.Controllers;

[ApiController]
[Authorize(Roles = Roles.Admin)]
[Route("api/admin/resources")]
public class AdminResourcesController(EtherFlowerDbContext db, PdfStorage storage) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<AdminResourceDto>>> GetAll(CancellationToken ct)
    {
        var resources = await db.Resources.AsNoTracking().OrderBy(r => r.Type).ThenBy(r => r.Title).ToListAsync(ct);
        var counts = await db.ResourceDownloads.AsNoTracking()
            .GroupBy(d => d.ResourceId)
            .Select(g => new { ResourceId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.ResourceId, x => x.Count, ct);

        return resources.Select(r => ToDto(r, counts.GetValueOrDefault(r.Id))).ToList();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AdminResourceDto>> GetById(int id, CancellationToken ct)
    {
        var resource = await db.Resources.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id, ct);
        if (resource is null) return NotFound();

        return ToDto(resource, await db.ResourceDownloads.CountAsync(d => d.ResourceId == id, ct));
    }

    /// <summary>Dodaje materiał wraz z plikiem PDF (multipart/form-data).</summary>
    [HttpPost]
    [RequestSizeLimit(22_000_000)]
    public async Task<ActionResult<AdminResourceDto>> Create([FromForm] AdminResourceRequest request, CancellationToken ct)
    {
        if (request.File is null)
            return Problem(title: "Dołącz plik PDF.", statusCode: StatusCodes.Status400BadRequest);

        if (await db.Resources.AnyAsync(r => r.Slug == request.Slug, ct))
            return Problem(title: "Materiał o takim adresie (slug) już istnieje.", statusCode: StatusCodes.Status409Conflict);

        var saved = await storage.SaveAsync(request.File, request.Slug, ct);
        if (saved.Error is not null)
            return Problem(title: saved.Error, statusCode: StatusCodes.Status400BadRequest);

        var resource = new Resource
        {
            Slug = request.Slug,
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Type = request.Type,
            Version = request.Version.Trim(),
            IsPublished = request.IsPublished,
            FileName = saved.FileName,
            FileSizeBytes = saved.SizeBytes
        };
        db.Resources.Add(resource);
        await db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = resource.Id }, ToDto(resource, 0));
    }

    /// <summary>Zmienia metadane materiału; dołączony plik PDF podmienia dotychczasowy.</summary>
    [HttpPut("{id:int}")]
    [RequestSizeLimit(22_000_000)]
    public async Task<ActionResult<AdminResourceDto>> Update(int id, [FromForm] AdminResourceRequest request, CancellationToken ct)
    {
        var resource = await db.Resources.FindAsync([id], ct);
        if (resource is null) return NotFound();

        if (await db.Resources.AnyAsync(r => r.Slug == request.Slug && r.Id != id, ct))
            return Problem(title: "Materiał o takim adresie (slug) już istnieje.", statusCode: StatusCodes.Status409Conflict);

        string? oldFileName = null;
        if (request.File is not null)
        {
            var saved = await storage.SaveAsync(request.File, request.Slug, ct);
            if (saved.Error is not null)
                return Problem(title: saved.Error, statusCode: StatusCodes.Status400BadRequest);

            if (!string.Equals(saved.FileName, resource.FileName, StringComparison.Ordinal))
                oldFileName = resource.FileName;

            resource.FileName = saved.FileName;
            resource.FileSizeBytes = saved.SizeBytes;
        }

        resource.Slug = request.Slug;
        resource.Title = request.Title.Trim();
        resource.Description = request.Description.Trim();
        resource.Type = request.Type;
        resource.Version = request.Version.Trim();
        resource.IsPublished = request.IsPublished;
        await db.SaveChangesAsync(ct);

        if (oldFileName is not null)
            storage.Delete(oldFileName); // stary plik po zmianie nazwy nie jest już potrzebny

        return ToDto(resource, await db.ResourceDownloads.CountAsync(d => d.ResourceId == id, ct));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var resource = await db.Resources.FindAsync([id], ct);
        if (resource is null) return NotFound();

        db.Resources.Remove(resource); // wpisy o pobraniach znikają kaskadowo
        await db.SaveChangesAsync(ct);
        storage.Delete(resource.FileName);
        return NoContent();
    }

    private AdminResourceDto ToDto(Resource r, int downloadCount)
    {
        var file = storage.Find(r.FileName);
        return new AdminResourceDto(r.Id, r.Slug, r.Title, r.Description, r.Type, r.FileName,
            file?.Length ?? r.FileSizeBytes, r.Version, r.IsPublished, r.PublishedAt, downloadCount, file is not null);
    }
}
