using EtherFlower.Api.Contracts;
using EtherFlower.Api.Extensions;
using EtherFlower.Api.Services;
using EtherFlower.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EtherFlower.Api.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController(OrderService orders, EtherFlowerDbContext db) : ControllerBase
{
    /// <summary>
    /// Składa zamówienie. Działa bez konta; jeśli żądanie ma ważny token, zamówienie zostaje przypisane do użytkownika.
    /// 201, 400 (dane), 409 (brak towaru), 422 (produkt niedostępny).
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<OrderConfirmationDto>> Create(CreateOrderRequest request, CancellationToken ct)
    {
        var result = await orders.PlaceOrderAsync(request, User.GetUserId(), ct);
        if (result.Order is null)
            return Problem(title: result.Error, statusCode: result.StatusCode);

        return CreatedAtAction(nameof(Get), new { id = result.Order.Id, email = request.Email }, result.Order);
    }

    /// <summary>Historia zamówień zalogowanego użytkownika.</summary>
    [Authorize]
    [HttpGet("mine")]
    public async Task<ActionResult<List<OrderSummaryDto>>> Mine(CancellationToken ct)
    {
        var userId = User.GetUserId();

        return await db.Orders.AsNoTracking()
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new OrderSummaryDto(o.Id, o.Status, o.Total, o.CreatedAt, o.Items.Sum(i => i.Quantity)))
            .ToListAsync(ct);
    }

    /// <summary>
    /// Szczegóły zamówienia: dla właściciela konta (token) albo dla osoby znającej adres e-mail użyty przy zakupie.
    /// W pozostałych przypadkach 404, więc nie da się przeglądać cudzych zamówień po kolejnych numerach.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderConfirmationDto>> Get(int id, [FromQuery] string? email, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var normalized = string.IsNullOrWhiteSpace(email) ? null : email.Trim().ToLower();

        if (userId is null && normalized is null)
            return NotFound();

        var order = await db.Orders.AsNoTracking()
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == id
                && ((userId != null && o.UserId == userId) || (normalized != null && o.Email.ToLower() == normalized)), ct);

        return order is null ? NotFound() : OrderService.ToDto(order);
    }
}
