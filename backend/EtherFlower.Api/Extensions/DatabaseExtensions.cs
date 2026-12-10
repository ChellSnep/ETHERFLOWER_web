using EtherFlower.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EtherFlower.Api.Extensions;

public static class DatabaseExtensions
{
    /// <summary>Tworzy bazę, jeśli nie istnieje, stosuje brakujące migracje i uruchamia seed.</summary>
    public static async Task ApplyMigrationsAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<EtherFlowerDbContext>();
        try
        {
            await db.Database.MigrateAsync();
            app.Logger.LogInformation("Baza danych PostgreSQL gotowa.");
        }
        catch (Exception ex)
        {
            // API startuje dalej, a /api/status pokaże problem.
            app.Logger.LogError(ex, "Nie udało się przygotować bazy danych. Sprawdź, czy PostgreSQL działa, czy connection string w User Secrets jest poprawny i czy istnieje migracja.");
        }
    }
}
