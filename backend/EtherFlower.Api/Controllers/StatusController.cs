using EtherFlower.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EtherFlower.Api.Controllers;

[ApiController]
[Route("api/status")]
public class StatusController(EtherFlowerDbContext db) : ControllerBase
{
    /// <summary>Stan połączenia z bazą, zastosowane migracje i liczba rekordów w tabelach.</summary>
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        if (!await db.Database.CanConnectAsync(ct))
            return Ok(new { database = "brak połączenia" });

        // Surowe zapytanie SQL przez EF Core (kolumna musi nazywać się "Value").
        var postgresVersion = await db.Database
            .SqlQueryRaw<string>("SELECT current_setting('server_version') AS \"Value\"")
            .SingleAsync(ct);

        return Ok(new
        {
            database = "połączono",
            postgresVersion,
            appliedMigrations = await db.Database.GetAppliedMigrationsAsync(ct),
            counts = new
            {
                categories = await db.Categories.CountAsync(ct),
                products = await db.Products.CountAsync(ct),
                loreArticles = await db.LoreArticles.CountAsync(ct),
                resources = await db.Resources.CountAsync(ct),
                orders = await db.Orders.CountAsync(ct)
            }
        });
    }
}
