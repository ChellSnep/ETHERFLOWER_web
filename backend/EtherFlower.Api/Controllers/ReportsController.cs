using EtherFlower.Api.Contracts;
using EtherFlower.Core;
using EtherFlower.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EtherFlower.Api.Controllers;

[ApiController]
[Authorize(Roles = Roles.Admin)]
[Route("api/reports")]
public class ReportsController(EtherFlowerDbContext db) : ControllerBase
{
    /// <summary>Najczęściej pobierane materiały – raport napisany w czystym SQL (zamiast LINQ).</summary>
    [HttpGet("top-downloads")]
    public async Task<ActionResult<List<TopDownloadDto>>> TopDownloads(CancellationToken ct)
    {
        const string sql = """
            SELECT r.slug  AS "Slug",
                   r.title AS "Title",
                   COUNT(d.id) AS "Downloads"
            FROM resources r
            LEFT JOIN resource_downloads d ON d.resource_id = r.id
            GROUP BY r.id, r.slug, r.title
            ORDER BY "Downloads" DESC, r.title
            LIMIT 10
            """;

        return await db.Database.SqlQueryRaw<TopDownloadDto>(sql).ToListAsync(ct);
    }
}
