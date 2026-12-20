using EtherFlower.Api.Services;
using EtherFlower.Core.Entities;
using EtherFlower.Tests.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace EtherFlower.Tests.Services;

/// <summary>
/// Logika zamówień na prawdziwym PostgreSQL: transakcje, blokowanie optymistyczne (xmin), zwrot towaru.
/// Każda "klientka" używa własnego DbContext (jak osobne żądania HTTP), więc współbieżność jest prawdziwa.
/// </summary>
[Collection(PostgresCollection.Name)]
public class OrderServiceTests(PostgresFixture postgres)
{
    private static async Task<PlaceOrderResult> PlaceAsync(string connectionString, string slug, int quantity)
    {
        await using var db = PostgresFixture.NewContext(connectionString);
        return await new OrderService(db).PlaceOrderAsync(TestData.OrderRequest(slug, quantity), userId: null, CancellationToken.None);
    }

    private static async Task<int> StockAsync(string connectionString, string slug)
    {
        await using var db = PostgresFixture.NewContext(connectionString);
        return await db.Products.Where(p => p.Slug == slug).Select(p => p.Stock).SingleAsync();
    }

    private async Task<string> DatabaseWithProductAsync(string slug, int stock, decimal price = 10m, ProductType type = ProductType.Physical)
    {
        var connectionString = await postgres.CreateDatabaseAsync();
        await using var db = PostgresFixture.NewContext(connectionString);
        await TestData.AddProductAsync(db, slug, price, stock, type);
        return connectionString;
    }

    [Fact]
    public async Task Order_decreases_stock_and_computes_total_from_database_prices()
    {
        var cs = await DatabaseWithProductAsync("miecz", stock: 10, price: 12.50m);

        var result = await PlaceAsync(cs, "miecz", 3);

        Assert.NotNull(result.Order);
        Assert.Equal(37.50m, result.Order.Total);
        Assert.Equal(OrderStatus.Paid, result.Order.Status);
        Assert.Equal(7, await StockAsync(cs, "miecz"));
    }

    [Fact]
    public async Task Two_parallel_orders_for_the_last_unit_only_one_succeeds()
    {
        var cs = await DatabaseWithProductAsync("ostatnia-sztuka", stock: 1);

        var results = await Task.WhenAll(PlaceAsync(cs, "ostatnia-sztuka", 1), PlaceAsync(cs, "ostatnia-sztuka", 1));

        Assert.Equal(1, results.Count(r => r.Order is not null));
        Assert.Equal(1, results.Count(r => r.StatusCode == StatusCodes.Status409Conflict));
        Assert.Equal(0, await StockAsync(cs, "ostatnia-sztuka"));

        await using var db = PostgresFixture.NewContext(cs);
        Assert.Equal(1, await db.Orders.CountAsync());
    }

    [Fact]
    public async Task Many_parallel_orders_never_oversell_and_stay_consistent()
    {
        const int stock = 5;
        var cs = await DatabaseWithProductAsync("ograniczony-zapas", stock);

        var results = await Task.WhenAll(Enumerable.Range(0, 12).Select(_ => PlaceAsync(cs, "ograniczony-zapas", 1)));

        var successes = results.Count(r => r.Order is not null);
        var left = await StockAsync(cs, "ograniczony-zapas");

        await using var db = PostgresFixture.NewContext(cs);
        Assert.InRange(successes, 1, stock);
        Assert.True(left >= 0);
        Assert.Equal(stock - successes, left);                                   // sprzedano dokładnie tyle, ile ubyło z magazynu
        Assert.Equal(successes, await db.Orders.CountAsync());
        Assert.Equal(successes, await db.OrderItems.SumAsync(i => i.Quantity));
    }

    [Fact]
    public async Task Failed_order_leaves_stock_and_orders_untouched()
    {
        var cs = await postgres.CreateDatabaseAsync();
        await using (var seed = PostgresFixture.NewContext(cs))
        {
            await TestData.AddProductAsync(seed, "dostepny", stock: 5);
            await TestData.AddProductAsync(seed, "wyprzedany", stock: 0);
        }

        var request = TestData.OrderRequest("dostepny", 1);
        request.Items.Add(new() { ProductSlug = "wyprzedany", Quantity = 1 });

        await using var db = PostgresFixture.NewContext(cs);
        var result = await new OrderService(db).PlaceOrderAsync(request, null, CancellationToken.None);

        Assert.Null(result.Order);
        Assert.Equal(StatusCodes.Status409Conflict, result.StatusCode);
        Assert.Equal(5, await StockAsync(cs, "dostepny"));                       // nic nie zostało zmienione
        Assert.Equal(0, await db.Orders.CountAsync());
    }

    [Fact]
    public async Task Unknown_or_inactive_product_is_rejected()
    {
        var cs = await postgres.CreateDatabaseAsync();
        await using (var seed = PostgresFixture.NewContext(cs))
            await TestData.AddProductAsync(seed, "ukryty", isActive: false);

        Assert.Equal(StatusCodes.Status422UnprocessableEntity, (await PlaceAsync(cs, "nie-ma-takiego", 1)).StatusCode);
        Assert.Equal(StatusCodes.Status422UnprocessableEntity, (await PlaceAsync(cs, "ukryty", 1)).StatusCode);
    }

    [Fact]
    public async Task Digital_product_does_not_use_stock_and_needs_no_address()
    {
        var cs = await DatabaseWithProductAsync("ebook", stock: 0, type: ProductType.Digital);
        var request = TestData.OrderRequest("ebook", 2);
        request.ShippingAddress = null;

        await using var db = PostgresFixture.NewContext(cs);
        var result = await new OrderService(db).PlaceOrderAsync(request, null, CancellationToken.None);

        Assert.NotNull(result.Order);
        Assert.Equal(0, await StockAsync(cs, "ebook"));
    }

    [Fact]
    public async Task Physical_product_requires_shipping_address()
    {
        var cs = await DatabaseWithProductAsync("ksiazka", stock: 5);
        var request = TestData.OrderRequest("ksiazka", 1);
        request.ShippingAddress = "  ";

        await using var db = PostgresFixture.NewContext(cs);
        var result = await new OrderService(db).PlaceOrderAsync(request, null, CancellationToken.None);

        Assert.Equal(StatusCodes.Status400BadRequest, result.StatusCode);
        Assert.Equal(5, await StockAsync(cs, "ksiazka"));
    }

    [Fact]
    public async Task Unit_price_is_a_snapshot_and_does_not_follow_later_price_changes()
    {
        var cs = await DatabaseWithProductAsync("drozeje", stock: 5, price: 10m);
        await PlaceAsync(cs, "drozeje", 1);

        await using (var db = PostgresFixture.NewContext(cs))
        {
            var product = await db.Products.SingleAsync();
            product.Price = 99m;
            await db.SaveChangesAsync();
        }

        await using var check = PostgresFixture.NewContext(cs);
        Assert.Equal(10m, (await check.OrderItems.SingleAsync()).UnitPrice);
    }

    [Fact]
    public async Task Cancelling_an_order_returns_physical_items_to_stock()
    {
        var cs = await DatabaseWithProductAsync("zwrot", stock: 10);
        var order = (await PlaceAsync(cs, "zwrot", 4)).Order!;
        Assert.Equal(6, await StockAsync(cs, "zwrot"));

        await using var db = PostgresFixture.NewContext(cs);
        var result = await new OrderService(db).ChangeStatusAsync(order.Id, OrderStatus.Cancelled, CancellationToken.None);

        Assert.NotNull(result.Order);
        Assert.Equal(OrderStatus.Cancelled, result.Order.Status);
        Assert.Equal(10, await StockAsync(cs, "zwrot"));
    }

    [Fact]
    public async Task Order_status_follows_allowed_transitions_only()
    {
        var cs = await DatabaseWithProductAsync("statusy", stock: 10);
        var id = (await PlaceAsync(cs, "statusy", 1)).Order!.Id;

        async Task<PlaceOrderResult> Change(OrderStatus status)
        {
            await using var db = PostgresFixture.NewContext(cs);
            return await new OrderService(db).ChangeStatusAsync(id, status, CancellationToken.None);
        }

        Assert.Equal(StatusCodes.Status409Conflict, (await Change(OrderStatus.Completed)).StatusCode); // Opłacone → Zrealizowane: niedozwolone
        Assert.NotNull((await Change(OrderStatus.Shipped)).Order);
        Assert.NotNull((await Change(OrderStatus.Completed)).Order);
        Assert.Equal(StatusCodes.Status409Conflict, (await Change(OrderStatus.Cancelled)).StatusCode); // zamknięte zamówienie
    }

    [Fact]
    public async Task Changing_status_of_a_missing_order_returns_404()
    {
        await using var db = PostgresFixture.NewContext(await postgres.CreateDatabaseAsync());

        var result = await new OrderService(db).ChangeStatusAsync(12345, OrderStatus.Paid, CancellationToken.None);

        Assert.Equal(StatusCodes.Status404NotFound, result.StatusCode);
    }
}
