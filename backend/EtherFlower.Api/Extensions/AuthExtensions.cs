using System.Text;
using EtherFlower.Api.Auth;
using EtherFlower.Core;
using EtherFlower.Infrastructure.Data;
using EtherFlower.Infrastructure.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace EtherFlower.Api.Extensions;

public static class AuthExtensions
{
    public static IServiceCollection AddAuth(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

        // Identity: użytkownicy, hasła (hashowane), role i blokada konta po wielu nieudanych logowaniach.
        services.AddIdentityCore<AppUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireNonAlphanumeric = false;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<EtherFlowerDbContext>();

        // Uwierzytelnianie tokenem JWT w nagłówku Authorization: Bearer ...
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((options, jwtOptions) =>
            {
                var jwt = jwtOptions.Value;
                options.MapInboundClaims = false; // zostawiamy krótkie nazwy claimów: sub, email, role
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(1),
                    NameClaimType = "name",
                    RoleClaimType = "role"
                };
            });

        services.AddAuthorization();
        services.AddSingleton<TokenService>();
        return services;
    }

    /// <summary>Tworzy role Admin i Customer oraz (jeśli podano w konfiguracji) konto administratora.</summary>
    public static async Task SeedIdentityAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var services = scope.ServiceProvider;

        // Bez poprawnego klucza aplikacja nie powinna wystartować (sprawdzane tu, a nie przy `dotnet ef`).
        var jwt = services.GetRequiredService<IOptions<JwtOptions>>().Value;
        if (Encoding.UTF8.GetByteCount(jwt.Key) < 32)
            throw new InvalidOperationException(
                "Brak klucza Jwt:Key albo ma mniej niż 32 znaki. Ustaw zmienną środowiskową Jwt__Key.");

        try
        {
            var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
            foreach (var role in new[] { Roles.Admin, Roles.Customer })
            {
                if (!await roles.RoleExistsAsync(role))
                    await roles.CreateAsync(new IdentityRole(role));
            }

            var email = app.Configuration["Admin:Email"];
            var password = app.Configuration["Admin:Password"];
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return; // konto administratora nie jest skonfigurowane

            var users = services.GetRequiredService<UserManager<AppUser>>();
            var admin = await users.FindByEmailAsync(email);
            if (admin is null)
            {
                admin = new AppUser { UserName = email, Email = email, DisplayName = "Administrator", EmailConfirmed = true };
                var result = await users.CreateAsync(admin, password);
                if (!result.Succeeded)
                    throw new InvalidOperationException(
                        "Nie udało się utworzyć konta administratora: " + string.Join("; ", result.Errors.Select(e => e.Description)));
            }

            if (!await users.IsInRoleAsync(admin, Roles.Admin))
                await users.AddToRoleAsync(admin, Roles.Admin);
        }
        catch (Exception ex)
        {
            app.Logger.LogError(ex, "Nie udało się przygotować ról i konta administratora (czy migracje zostały zastosowane?).");
        }
    }
}
