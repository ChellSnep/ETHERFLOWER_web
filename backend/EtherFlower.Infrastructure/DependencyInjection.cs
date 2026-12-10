using EtherFlower.Infrastructure.Data;
using EtherFlower.Infrastructure.Data.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EtherFlower.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<EtherFlowerDbContext>(options => options
            .UseNpgsql(connectionString)
            // Seed uruchamiany przez Migrate() (aplikacja) i `dotnet ef database update` (narzędzie).
            .UseAsyncSeeding((context, _, ct) =>
                DataSeeder.SeedAsync((EtherFlowerDbContext)context, ct))
            .UseSeeding((context, _) =>
                DataSeeder.SeedAsync((EtherFlowerDbContext)context, CancellationToken.None).GetAwaiter().GetResult()));

        return services;
    }
}
