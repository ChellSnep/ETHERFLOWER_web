using EtherFlower.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace EtherFlower.Tests.Database;

[Collection(PostgresCollection.Name)]
public class MigrationTests(PostgresFixture postgres)
{
    [Fact]
    public async Task Migrations_create_all_expected_tables()
    {
        await using var db = PostgresFixture.NewContext(await postgres.CreateDatabaseAsync());

        var tables = await db.Database
            .SqlQueryRaw<string>("SELECT table_name AS \"Value\" FROM information_schema.tables WHERE table_schema = 'public'")
            .ToListAsync();

        string[] expected =
        [
            "categories", "products", "product_images", "orders", "order_items",
            "resources", "resource_downloads", "lore_articles", "users", "roles", "user_roles"
        ];

        foreach (var table in expected)
            Assert.Contains(table, tables);
    }

    [Fact]
    public async Task Check_constraints_exist_in_the_database()
    {
        await using var db = PostgresFixture.NewContext(await postgres.CreateDatabaseAsync());

        var constraints = await db.Database
            .SqlQueryRaw<string>("SELECT conname AS \"Value\" FROM pg_constraint WHERE contype = 'c'")
            .ToListAsync();

        string[] expected =
        [
            "CK_products_price", "CK_products_stock", "CK_orders_total",
            "CK_order_items_quantity", "CK_order_items_unit_price", "CK_resources_file_size_bytes"
        ];

        foreach (var constraint in expected)
            Assert.Contains(constraint, constraints);
    }

    [Fact]
    public async Task Model_has_no_pending_changes()
    {
        // Pilnuje, żeby po zmianie encji nie zapomnieć o nowej migracji (dotnet ef migrations add).
        await using var db = PostgresFixture.NewContext(await postgres.CreateDatabaseAsync());

        Assert.False(db.Database.HasPendingModelChanges(),
            "Model różni się od migracji. Dodaj migrację: dotnet ef migrations add <Nazwa> ...");
    }
}
