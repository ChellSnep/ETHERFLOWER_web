using EtherFlower.Api.Contracts;
using EtherFlower.Api.Extensions;
using EtherFlower.Api.Services;
using EtherFlower.Core;
using EtherFlower.Core.Entities;
using EtherFlower.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EtherFlower.Api.Controllers;

[ApiController]
[Authorize(Roles = Roles.Admin)]
[Route("api/admin/orders")]
public class AdminOrdersController(EtherFlowerDbContext db, OrderService orders) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<AdminOrderListItemDto>>> GetAll(
        [FromQuery] OrderStatus? status, [FromQuery] string? search,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = db.Orders.AsNoTracking().AsQueryable();
        if (status is { } s)
            query = query.Where(o => o.Status == s);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{LikeHelper.Escape(search.Trim())}%";
            query = query.Where(o => EF.Functions.ILike(o.Email, pattern) || EF.Functions.ILike(o.CustomerName, pattern));
        }

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(o => o.CreatedAt).ThenByDescending(o => o.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(o => new AdminOrderListItemDto(o.Id, o.Email, o.CustomerName, o.Status, o.Total, o.CreatedAt,
                o.Items.Sum(i => i.Quantity), o.UserId != null))
            .ToListAsync(ct);

        return new PagedResult<AdminOrderListItemDto>(items, page, pageSize, total, (int)Math.Ceiling(total / (double)pageSize));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderConfirmationDto>> GetById(int id, CancellationToken ct)
    {
        var order = await db.Orders.AsNoTracking()
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == id, ct);

        return order is null ? NotFound() : OrderService.ToDto(order);
    }

    /// <summary>Zmienia status zamówienia (dozwolone przejścia: Nowe→Opłacone→Wysłane→Zrealizowane, anulowanie do wysyłki włącznie).</summary>
    [HttpPut("{id:int}/status")]
    public async Task<ActionResult<OrderConfirmationDto>> ChangeStatus(int id, ChangeOrderStatusRequest request, CancellationToken ct)
    {
        var result = await orders.ChangeStatusAsync(id, request.Status, ct);
        if (result.Order is null)
            return Problem(title: result.Error, statusCode: result.StatusCode);

        return result.Order;
    }
}
