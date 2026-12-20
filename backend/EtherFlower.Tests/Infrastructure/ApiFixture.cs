using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using EtherFlower.Api.Contracts;
using EtherFlower.Core.Entities;
using EtherFlower.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EtherFlower.Tests.Infrastructure;

/// <summary>Wspólny dla klasy testowej: kontener PostgreSQL + uruchomiona aplikacja + metody pomocnicze.</summary>
public sealed class ApiFixture : IAsyncLifetime
{
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly PostgresFixture _postgres = new();

    public ApiFactory Factory { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await _postgres.InitializeAsync();
        Factory = new ApiFactory(await _postgres.CreateDatabaseAsync());
        _ = Factory.Server; // start aplikacji: migracje, dane przykładowe, konto administratora
    }

    public async Task DisposeAsync()
    {
        await Factory.DisposeAsync();
        Factory.RestoreEnvironment();
        await _postgres.DisposeAsync();
    }

    public HttpClient CreateClient(string? token = null)
    {
        var client = Factory.CreateClient();
        if (token is not null)
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    public async Task ExecuteDbAsync(Func<EtherFlowerDbContext, Task> action)
    {
        using var scope = Factory.Services.CreateScope();
        await action(scope.ServiceProvider.GetRequiredService<EtherFlowerDbContext>());
    }

    public async Task<T> QueryDbAsync<T>(Func<EtherFlowerDbContext, Task<T>> query)
    {
        using var scope = Factory.Services.CreateScope();
        return await query(scope.ServiceProvider.GetRequiredService<EtherFlowerDbContext>());
    }

    /// <summary>Dodaje produkt bezpośrednio do bazy i zwraca jego unikalny slug.</summary>
    public async Task<string> SeedProductAsync(
        decimal price = 10m, int stock = 10, ProductType type = ProductType.Physical, bool isActive = true,
        string? name = null)
    {
        var slug = "p-" + Guid.NewGuid().ToString("N")[..10];
        await ExecuteDbAsync(async db =>
        {
            var product = await TestData.AddProductAsync(db, slug, price, stock, type, isActive);
            if (name is not null)
            {
                product.Name = name;
                await db.SaveChangesAsync();
            }
        });
        return slug;
    }

    public async Task<AuthResponse> RegisterAsync(string? email = null, string password = "Haslo1234")
    {
        email ??= $"user-{Guid.NewGuid():N}@example.com";
        using var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/register",
            new RegisterRequest { Email = email, Password = password, DisplayName = "Tester" }, Json);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<AuthResponse>(Json))!;
    }

    public async Task<string> LoginAdminAsync()
    {
        using var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login",
            new LoginRequest { Email = ApiFactory.AdminEmail, Password = ApiFactory.AdminPassword }, Json);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<AuthResponse>(Json))!.AccessToken;
    }

    public static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response)
    {
        using var document = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        return document.RootElement.Clone();
    }
}
