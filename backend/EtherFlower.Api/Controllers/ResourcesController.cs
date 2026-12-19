using EtherFlower.Api.Contracts;
using EtherFlower.Api.Extensions;
using EtherFlower.Api.Storage;
using EtherFlower.Core.Entities;
using EtherFlower.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EtherFlower.Api.Controllers;

[ApiController]
[Route("api/resources")]
public class ResourcesController(EtherFlowerDbContext db, PdfStorage storage) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ResourceDto>>> GetAll(CancellationToken ct)
    {
        var rows = await db.Resources.AsNoTracking()
            .Where(r => r.IsPublished)
            .OrderBy(r => r.Type).ThenBy(r => r.Title)
            .Select(r => new ResourceRow(r.Slug, r.Title, r.Description, r.Type, r.Version, r.FileName,
                r.FileSizeBytes, r.PublishedAt, r.Downloads.Count()))
            .ToListAsync(ct);

        return rows.Select(ToDto).ToList();
    }

    [HttpGet("{slug}")]
    public async Task<ActionResult<ResourceDto>> GetBySlug(string slug, CancellationToken ct)
    {
        var row = await db.Resources.AsNoTracking()
            .Where(r => r.IsPublished && r.Slug == slug)
            .Select(r => new ResourceRow(r.Slug, r.Title, r.Description, r.Type, r.Version, r.FileName,
                r.FileSizeBytes, r.PublishedAt, r.Downloads.Count()))
            .FirstOrDefaultAsync(ct);

        return row is null ? NotFound() : ToDto(row);
    }

    /// <summary>
    /// Zwraca plik PDF. Bez parametrów – pobranie (załącznik, zapisywane w statystykach).
    /// Z ?inline=true – podgląd w przeglądarce (nie liczy się jako pobranie).
    /// </summary>
    [HttpGet("{slug}/file")]
    public async Task<IActionResult> GetFile(string slug, [FromQuery] bool inline = false, CancellationToken ct = default)
    {
        var resource = await db.Resources.AsNoTracking()
            .Where(r => r.IsPublished && r.Slug == slug)
            .Select(r => new { r.Id, r.FileName })
            .FirstOrDefaultAsync(ct);

        if (resource is null)
            return NotFound();

        var file = storage.Find(resource.FileName);
        if (file is null)
            return NotFound(new ProblemDetails
            {
                Title = "Plik nie jest dostępny",
                Detail = $"Brak pliku '{resource.FileName}' w folderze {storage.RootPath}."
            });

        if (!inline)
        {
            db.ResourceDownloads.Add(new ResourceDownload { ResourceId = resource.Id, UserId = User.GetUserId() });
            await db.SaveChangesAsync(ct);
        }

        // PhysicalFile strumieniuje plik z dysku (bez wczytywania całości do pamięci)
        // i obsługuje żądania zakresów, więc przeglądarka może ładować duże PDF-y częściami.
        return PhysicalFile(file.FullName, "application/pdf",
            fileDownloadName: inline ? null : resource.FileName,
            enableRangeProcessing: true);
    }

    private ResourceDto ToDto(ResourceRow r)
    {
        var file = storage.Find(r.FileName);
        return new ResourceDto(r.Slug, r.Title, r.Description, r.Type, r.Version,
            file?.Length ?? r.FileSizeBytes, r.PublishedAt, file is not null, r.DownloadCount);
    }

    private record ResourceRow(
        string Slug, string Title, string Description, ResourceType Type, string Version,
        string FileName, long FileSizeBytes, DateTimeOffset PublishedAt, int DownloadCount);
}
