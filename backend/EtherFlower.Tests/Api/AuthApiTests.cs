using System.Net;
using System.Net.Http.Json;
using EtherFlower.Api.Contracts;
using EtherFlower.Core;
using EtherFlower.Tests.Infrastructure;

namespace EtherFlower.Tests.Api;

public class AuthApiTests(ApiFixture api) : IClassFixture<ApiFixture>
{
    private static LoginRequest Login(string email, string password) => new() { Email = email, Password = password };

    [Fact]
    public async Task Registration_returns_a_token_and_the_customer_role()
    {
        using var client = api.CreateClient();
        var email = $"nowy-{Guid.NewGuid():N}@example.com";

        var response = await client.PostAsJsonAsync("/api/auth/register",
            new RegisterRequest { Email = email, Password = "Haslo1234", DisplayName = "Nowy" }, ApiFixture.Json);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>(ApiFixture.Json);
        Assert.False(string.IsNullOrWhiteSpace(auth!.AccessToken));
        Assert.Equal(email, auth.User.Email);
        Assert.Contains(Roles.Customer, auth.User.Roles);
        Assert.DoesNotContain(Roles.Admin, auth.User.Roles);
    }

    [Theory]
    [InlineData("Haslo1234")]      // 9 znaków, wielka i mała litera, cyfra
    [InlineData("Abcdefg1")]       // dokładnie 8 znaków
    public async Task Password_policy_accepts_valid_passwords(string password)
    {
        using var client = api.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/register",
            new RegisterRequest { Email = $"ok-{Guid.NewGuid():N}@example.com", Password = password, DisplayName = "X" }, ApiFixture.Json);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Theory]
    [InlineData("Ab1")]            // za krótkie
    [InlineData("haslo1234")]      // brak wielkiej litery
    [InlineData("HASLO1234")]      // brak małej litery
    [InlineData("HasloHaslo")]     // brak cyfry
    public async Task Weak_passwords_are_rejected_with_a_message(string password)
    {
        using var client = api.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/register",
            new RegisterRequest { Email = $"slabe-{Guid.NewGuid():N}@example.com", Password = password, DisplayName = "X" }, ApiFixture.Json);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await ApiFixture.ReadJsonAsync(response);
        Assert.True(body.GetProperty("errors").TryGetProperty("Password", out _));
    }

    [Fact]
    public async Task Duplicate_email_is_rejected()
    {
        var email = $"dubel-{Guid.NewGuid():N}@example.com";
        await api.RegisterAsync(email);
        using var client = api.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/register",
            new RegisterRequest { Email = email.ToUpperInvariant(), Password = "Haslo1234", DisplayName = "X" }, ApiFixture.Json);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await ApiFixture.ReadJsonAsync(response);
        Assert.True(body.GetProperty("errors").TryGetProperty("Email", out _));
    }

    [Fact]
    public async Task Login_succeeds_with_correct_credentials_and_fails_otherwise()
    {
        var email = $"login-{Guid.NewGuid():N}@example.com";
        await api.RegisterAsync(email, "Haslo1234");
        using var client = api.CreateClient();

        var ok = await client.PostAsJsonAsync("/api/auth/login", Login(email, "Haslo1234"), ApiFixture.Json);
        var wrongPassword = await client.PostAsJsonAsync("/api/auth/login", Login(email, "ZleHaslo1"), ApiFixture.Json);
        var unknownUser = await client.PostAsJsonAsync("/api/auth/login", Login("nikt@example.com", "Haslo1234"), ApiFixture.Json);

        Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, wrongPassword.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unknownUser.StatusCode);
    }

    [Fact]
    public async Task Account_is_locked_after_five_failed_attempts()
    {
        var email = $"blokada-{Guid.NewGuid():N}@example.com";
        await api.RegisterAsync(email, "Haslo1234");
        using var client = api.CreateClient();

        for (var i = 0; i < 5; i++)
            await client.PostAsJsonAsync("/api/auth/login", Login(email, "Zle1Haslo"), ApiFixture.Json);

        var withCorrectPassword = await client.PostAsJsonAsync("/api/auth/login", Login(email, "Haslo1234"), ApiFixture.Json);

        Assert.Equal(HttpStatusCode.Locked, withCorrectPassword.StatusCode);
    }

    [Fact]
    public async Task Me_endpoint_requires_a_valid_token()
    {
        var auth = await api.RegisterAsync();
        using var anonymous = api.CreateClient();
        using var garbage = api.CreateClient("to.nie.jest.token");
        using var signedIn = api.CreateClient(auth.AccessToken);

        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.GetAsync("/api/auth/me")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await garbage.GetAsync("/api/auth/me")).StatusCode);

        var me = await signedIn.GetFromJsonAsync<UserInfoDto>("/api/auth/me", ApiFixture.Json);
        Assert.Equal(auth.User.Email, me!.Email);
    }

    [Fact]
    public async Task Orders_are_linked_to_the_logged_in_user()
    {
        var owner = await api.RegisterAsync();
        var stranger = await api.RegisterAsync();
        var slug = await api.SeedProductAsync(stock: 10);

        using var ownerClient = api.CreateClient(owner.AccessToken);
        var created = await (await ownerClient.PostAsJsonAsync("/api/orders", TestData.OrderRequest(slug, 2), ApiFixture.Json))
            .Content.ReadFromJsonAsync<OrderConfirmationDto>(ApiFixture.Json);

        using var anonymous = api.CreateClient();
        using var strangerClient = api.CreateClient(stranger.AccessToken);

        var mine = await ownerClient.GetFromJsonAsync<List<OrderSummaryDto>>("/api/orders/mine", ApiFixture.Json);
        var strangersOrders = await strangerClient.GetFromJsonAsync<List<OrderSummaryDto>>("/api/orders/mine", ApiFixture.Json);

        Assert.Equal(created!.Id, Assert.Single(mine!).Id);
        Assert.Equal(2, mine![0].ItemCount);
        Assert.Empty(strangersOrders!);
        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.GetAsync("/api/orders/mine")).StatusCode);

        // właściciel widzi zamówienie bez podawania e-maila, obcy użytkownik nie
        Assert.Equal(HttpStatusCode.OK, (await ownerClient.GetAsync($"/api/orders/{created.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await strangerClient.GetAsync($"/api/orders/{created.Id}")).StatusCode);
    }

    [Fact]
    public async Task Admin_endpoints_require_the_admin_role()
    {
        var customer = await api.RegisterAsync();
        var adminToken = await api.LoginAdminAsync();
        using var anonymous = api.CreateClient();
        using var customerClient = api.CreateClient(customer.AccessToken);
        using var adminClient = api.CreateClient(adminToken);

        string[] protectedUrls = ["/api/admin/dashboard", "/api/admin/products", "/api/admin/orders", "/api/admin/resources", "/api/reports/top-downloads"];

        foreach (var url in protectedUrls)
        {
            Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.GetAsync(url)).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await customerClient.GetAsync(url)).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await adminClient.GetAsync(url)).StatusCode);
        }
    }

    [Fact]
    public async Task Admin_account_is_created_at_startup_with_the_admin_role()
    {
        using var client = api.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", Login(ApiFactory.AdminEmail, ApiFactory.AdminPassword), ApiFixture.Json);

        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>(ApiFixture.Json);
        Assert.Contains(Roles.Admin, auth!.User.Roles);
    }
}
