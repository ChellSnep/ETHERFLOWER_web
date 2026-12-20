using System.Text.Json.Serialization;
using EtherFlower.Api.Extensions;
using EtherFlower.Api.Services;
using EtherFlower.Api.Storage;
using EtherFlower.Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Brak ConnectionStrings:Default – ustaw zmienną środowiskową ConnectionStrings__Default (w Dockerze robi to docker-compose.yml).");

builder.Services
    .AddControllers()
    // Enumy w JSON jako tekst ("Physical"), a nie liczby (0).
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddOpenApi();
builder.Services.AddInfrastructure(connectionString);
builder.Services.AddAuth(builder.Configuration);

builder.Services.Configure<StorageOptions>(builder.Configuration.GetSection("Storage"));
builder.Services.AddSingleton<PdfStorage>();
builder.Services.AddScoped<OrderService>();

var app = builder.Build();

await app.ApplyMigrationsAsync();
await app.SeedIdentityAsync();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(); // http://localhost:5080/scalar
}

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/", () => Results.Redirect("/scalar")).ExcludeFromDescription();

app.Run();

// Udostępnia klasę Program projektowi testów (WebApplicationFactory<Program>).
public partial class Program;
