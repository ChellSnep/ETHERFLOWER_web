using System.Net;
using System.Net.Http.Json;
using EtherFlower.Api.Contracts;
using EtherFlower.Core.Entities;
using EtherFlower.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace EtherFlower.Tests.Api;

public class OrdersApiTests(ApiFixture api) : IClassFixture<ApiFixture>
{
    private Task<int> StockAsync(string slug) =>
        api.QueryDbAsync(db => db.Products.Where(p => p.Slug == slug).Select(p => p.Stock).SingleAsync());

    [Fact]
    public async Task Valid_order_returns_201_and_decreases_stock()
    {
        var slug = await api.SeedProductAsync(price: 25m, stock: 5);
        using var client = api.CreateClient();

        var response = await client.PostAsJsonAsync("/api/orders", TestData.OrderRequest(slug, 2), ApiFixture.Json);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        var order = await response.Content.ReadFromJsonAsync<OrderConfirmationDto>(ApiFixture.Json);
        Assert.Equal(50m, order!.Total);
        Assert.Equal(OrderStatus.Paid, order.Status);
        Assert.Equal(3, await StockAsync(slug));
    }

    [Fact]
    public async Task Client_supplied_prices_are_ignored()
    {
        var slug = await api.SeedProductAsync(price: 100m);
        using var client = api.CreateClient();

        var response = await client.PostAsJsonAsync("/api/orders", new
        {
            email = "jan@example.com",
            customerName = "Jan",
            shippingAddress = "adres",
            items = new[] { new { productSlug = slug, quantity = 1, unitPrice = 0.01m } }
        }, ApiFixture.Json);

        var order = await response.Content.ReadFromJsonAsync<OrderConfirmationDto>(ApiFixture.Json);
        Assert.Equal(100m, order!.Total);
    }

    [Fact]
    public async Task Invalid_data_returns_400_with_field_errors()
    {
        var slug = await api.SeedProductAsync();
        using var client = api.CreateClient();
        var request = TestData.OrderRequest(slug, 1, email: "to-nie-jest-email");

        var response = await client.PostAsJsonAsync("/api/orders", request, ApiFixture.Json);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await ApiFixture.ReadJsonAsync(response);
        Assert.True(body.GetProperty("errors").TryGetProperty("Email", out _));
    }

    [Fact]
    public async Task Empty_cart_and_excessive_quantity_are_rejected()
    {
        var slug = await api.SeedProductAsync(stock: 100);
        using var client = api.CreateClient();

        var empty = TestData.OrderRequest(slug, 1);
        empty.Items.Clear();

        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync("/api/orders", empty, ApiFixture.Json)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync("/api/orders", TestData.OrderRequest(slug, 21), ApiFixture.Json)).StatusCode);
    }

    [Fact]
    public async Task Unknown_product_returns_422()
    {
        using var client = api.CreateClient();

        var response = await client.PostAsJsonAsync("/api/orders", TestData.OrderRequest("nie-istnieje", 1), ApiFixture.Json);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    [Fact]
    public async Task Physical_product_without_address_returns_400_and_keeps_stock()
    {
        var slug = await api.SeedProductAsync(stock: 4);
        using var client = api.CreateClient();
        var request = TestData.OrderRequest(slug, 1);
        request.ShippingAddress = null;

        var response = await client.PostAsJsonAsync("/api/orders", request, ApiFixture.Json);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(4, await StockAsync(slug));
    }

    [Fact]
    public async Task Digital_product_can_be_ordered_without_address()
    {
        var slug = await api.SeedProductAsync(stock: 0, type: ProductType.Digital);
        using var client = api.CreateClient();
        var request = TestData.OrderRequest(slug, 1);
        request.ShippingAddress = null;

        var response = await client.PostAsJsonAsync("/api/orders", request, ApiFixture.Json);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Ordering_more_than_available_returns_409_and_keeps_stock()
    {
        var slug = await api.SeedProductAsync(stock: 2);
        using var client = api.CreateClient();

        var response = await client.PostAsJsonAsync("/api/orders", TestData.OrderRequest(slug, 3), ApiFixture.Json);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(2, await StockAsync(slug));
    }

    [Fact]
    public async Task Two_simultaneous_http_orders_for_the_last_unit_one_wins()
    {
        var slug = await api.SeedProductAsync(stock: 1);
        using var client = api.CreateClient();

        var responses = await Task.WhenAll(
            client.PostAsJsonAsync("/api/orders", TestData.OrderRequest(slug, 1, "a@example.com"), ApiFixture.Json),
            client.PostAsJsonAsync("/api/orders", TestData.OrderRequest(slug, 1, "b@example.com"), ApiFixture.Json));

        Assert.Equal(1, responses.Count(r => r.StatusCode == HttpStatusCode.Created));
        Assert.Equal(1, responses.Count(r => r.StatusCode == HttpStatusCode.Conflict));
        Assert.Equal(0, await StockAsync(slug));
    }

    [Fact]
    public async Task Guest_can_read_an_order_only_with_the_matching_email()
    {
        var slug = await api.SeedProductAsync();
        using var client = api.CreateClient();
        var created = await (await client.PostAsJsonAsync("/api/orders", TestData.OrderRequest(slug, 1, "Gosc@Example.com"), ApiFixture.Json))
            .Content.ReadFromJsonAsync<OrderConfirmationDto>(ApiFixture.Json);

        var correct = await client.GetAsync($"/api/orders/{created!.Id}?email=gosc@example.com");   // wielkość liter nie ma znaczenia
        var wrong = await client.GetAsync($"/api/orders/{created.Id}?email=ktos@example.com");
        var missing = await client.GetAsync($"/api/orders/{created.Id}");

        Assert.Equal(HttpStatusCode.OK, correct.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, wrong.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }
}
