using EtherFlower.Api.Contracts;
using EtherFlower.Core.Entities;
using EtherFlower.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EtherFlower.Api.Services;

public record PlaceOrderResult(OrderConfirmationDto? Order, int StatusCode, string? Error)
{
    public static PlaceOrderResult Success(OrderConfirmationDto order) => new(order, StatusCodes.Status201Created, null);
    public static PlaceOrderResult Failure(int statusCode, string error) => new(null, statusCode, error);
}

/// <summary>
/// Składanie zamówień. Wszystko dzieje się w jednej transakcji bazodanowej: utworzenie zamówienia i pozycji
/// oraz zmniejszenie stanów magazynowych. Błąd na dowolnym etapie wycofuje całość.
/// </summary>
public class OrderService(EtherFlowerDbContext db)
{
    private const int MaxAttempts = 3;

    public async Task<PlaceOrderResult> PlaceOrderAsync(CreateOrderRequest request, string? userId, CancellationToken ct)
    {
        // Ten sam produkt podany dwa razy traktujemy jako jedną pozycję z sumą ilości.
        var wanted = request.Items
            .GroupBy(i => i.ProductSlug)
            .ToDictionary(g => g.Key, g => g.Sum(i => i.Quantity));

        if (wanted.Values.Any(quantity => quantity > OrderLimits.MaxQuantityPerProduct))
            return PlaceOrderResult.Failure(StatusCodes.Status400BadRequest,
                $"Maksymalna ilość jednego produktu w zamówieniu to {OrderLimits.MaxQuantityPerProduct}.");

        // Blokowanie optymistyczne: jeśli ktoś inny zmienił stan produktu między odczytem a zapisem,
        // EF zgłasza DbUpdateConcurrencyException (UPDATE ... WHERE xmin = ...). Wtedy próbujemy od nowa na świeżych danych.
        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            try
            {
                return await TryPlaceOrderAsync(request, wanted, userId, ct);
            }
            catch (DbUpdateConcurrencyException)
            {
                db.ChangeTracker.Clear(); // wyrzucamy nieaktualne encje
            }
        }

        return PlaceOrderResult.Failure(StatusCodes.Status409Conflict,
            "Dostępność produktów zmieniała się w trakcie składania zamówienia. Spróbuj ponownie.");
    }

    private async Task<PlaceOrderResult> TryPlaceOrderAsync(
        CreateOrderRequest request, Dictionary<string, int> wanted, string? userId, CancellationToken ct)
    {
        // Dispose bez Commit = automatyczny rollback (wczesne return i wyjątki poniżej).
        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        var slugs = wanted.Keys.ToList();
        var products = await db.Products
            .Where(p => p.IsActive && slugs.Contains(p.Slug))
            .ToListAsync(ct);

        if (products.Count != slugs.Count)
            return PlaceOrderResult.Failure(StatusCodes.Status422UnprocessableEntity,
                "Niektóre produkty z koszyka nie są już dostępne w sklepie.");

        if (products.Any(p => p.Type == ProductType.Physical) && string.IsNullOrWhiteSpace(request.ShippingAddress))
            return PlaceOrderResult.Failure(StatusCodes.Status400BadRequest,
                "Podaj adres dostawy – w koszyku są produkty fizyczne.");

        // Najpierw sprawdzamy wszystkie stany, dopiero potem cokolwiek zmieniamy.
        var insufficient = products.FirstOrDefault(p => p.Type == ProductType.Physical && p.Stock < wanted[p.Slug]);
        if (insufficient is not null)
            return PlaceOrderResult.Failure(StatusCodes.Status409Conflict,
                $"Produkt „{insufficient.Name}”: dostępne tylko {insufficient.Stock} szt.");

        var order = new Order
        {
            Email = request.Email.Trim(),
            CustomerName = request.CustomerName.Trim(),
            ShippingAddress = string.IsNullOrWhiteSpace(request.ShippingAddress) ? null : request.ShippingAddress.Trim(),
            UserId = userId, // null przy zakupie bez konta
            Status = OrderStatus.Paid // płatność jest symulowana
        };

        foreach (var product in products)
        {
            var quantity = wanted[product.Slug];

            if (product.Type == ProductType.Physical)
                product.Stock -= quantity; // produkty cyfrowe nie mają ograniczonego zapasu

            // Cena pochodzi z bazy i jest kopiowana do pozycji (późniejsza zmiana ceny nie zmieni zamówienia).
            order.Items.Add(new OrderItem { Product = product, Quantity = quantity, UnitPrice = product.Price });
        }

        order.Total = order.Items.Sum(i => i.UnitPrice * i.Quantity);
        db.Orders.Add(order);

        // INSERT zamówienia i pozycji oraz UPDATE produktów (WHERE id = ... AND xmin = ...) w jednej transakcji.
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        return PlaceOrderResult.Success(ToDto(order));
    }

    private static readonly Dictionary<OrderStatus, OrderStatus[]> AllowedTransitions = new()
    {
        [OrderStatus.New] = [OrderStatus.Paid, OrderStatus.Cancelled],
        [OrderStatus.Paid] = [OrderStatus.Shipped, OrderStatus.Cancelled],
        [OrderStatus.Shipped] = [OrderStatus.Completed, OrderStatus.Cancelled],
        [OrderStatus.Completed] = [],
        [OrderStatus.Cancelled] = []
    };

    /// <summary>
    /// Zmiana statusu zamówienia przez administratora. Anulowanie zwraca produkty fizyczne do magazynu –
    /// zmiana statusu i zwrot stanów dzieją się w jednej transakcji (z ponawianiem przy konflikcie xmin).
    /// </summary>
    public async Task<PlaceOrderResult> ChangeStatusAsync(int orderId, OrderStatus newStatus, CancellationToken ct)
    {
        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            try
            {
                return await TryChangeStatusAsync(orderId, newStatus, ct);
            }
            catch (DbUpdateConcurrencyException)
            {
                db.ChangeTracker.Clear();
            }
        }

        return PlaceOrderResult.Failure(StatusCodes.Status409Conflict,
            "Dane zmieniły się w trakcie operacji. Odśwież stronę i spróbuj ponownie.");
    }

    private async Task<PlaceOrderResult> TryChangeStatusAsync(int orderId, OrderStatus newStatus, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        var order = await db.Orders
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == orderId, ct);

        if (order is null)
            return PlaceOrderResult.Failure(StatusCodes.Status404NotFound, "Nie znaleziono zamówienia.");

        if (!AllowedTransitions[order.Status].Contains(newStatus))
            return PlaceOrderResult.Failure(StatusCodes.Status409Conflict,
                $"Nie można zmienić statusu z „{order.Status}” na „{newStatus}”.");

        if (newStatus == OrderStatus.Cancelled)
        {
            foreach (var item in order.Items.Where(i => i.Product.Type == ProductType.Physical))
                item.Product.Stock += item.Quantity;
        }

        order.Status = newStatus;

        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        return PlaceOrderResult.Success(ToDto(order));
    }

    public static OrderConfirmationDto ToDto(Order order) => new(
        order.Id, order.Status, order.Total, order.CreatedAt, order.Email, order.CustomerName, order.ShippingAddress,
        order.Items
            .OrderBy(i => i.Product.Name)
            .Select(i => new OrderLineDto(i.Product.Name, i.Quantity, i.UnitPrice, i.UnitPrice * i.Quantity))
            .ToList());
}
