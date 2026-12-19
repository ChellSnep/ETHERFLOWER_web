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
[Route("api/admin/dashboard")]
public class AdminDashboardController(EtherFlowerDbContext db) : ControllerBase
{
    private const int LowStockThreshold = 3;

    [HttpGet]
    public async Task<ActionResult<AdminDashboardDto>> Get(CancellationToken ct)
    {
        var byStatus = await db.Orders.AsNoTracking()
            .GroupBy(o => o.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        // Przychód nie obejmuje anulowanych zamówień.
        var revenue = await db.Orders.AsNoTracking()
            .Where(o => o.Status != OrderStatus.Cancelled)
            .SumAsync(o => (decimal?)o.Total, ct) ?? 0m;

        var lowStock = await db.Products.AsNoTracking()
            .Where(p => p.IsActive && p.Type == ProductType.Physical && p.Stock <= LowStockThreshold)
            .OrderBy(p => p.Stock).ThenBy(p => p.Name)
            .Select(p => new LowStockDto(p.Id, p.Name, p.Stock))
            .Take(10)
            .ToListAsync(ct);

        return new AdminDashboardDto(
            OrdersTotal: byStatus.Sum(x => x.Count),
            OrdersByStatus: byStatus.ToDictionary(x => x.Status.ToString(), x => x.Count),
            Revenue: revenue,
            ActiveProducts: await db.Products.CountAsync(p => p.IsActive, ct),
            Users: await db.Users.CountAsync(ct),
            Downloads: await db.ResourceDownloads.CountAsync(ct),
            LowStock: lowStock);
    }
}
