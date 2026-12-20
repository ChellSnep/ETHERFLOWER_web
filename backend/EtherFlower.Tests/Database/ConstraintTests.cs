using EtherFlower.Core.Entities;
using EtherFlower.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace EtherFlower.Tests.Database;

/// <summary>Reguły integralności pilnowane przez samą bazę danych, niezależnie od kodu aplikacji.</summary>
[Collection(PostgresCollection.Name)]
public class ConstraintTests(PostgresFixture postgres)
{
    private const string CheckViolation = "23514";
    private const string UniqueViolation = "23505";
    private const string ForeignKeyViolation = "23503";

    private static async Task AssertSqlStateAsync(string sqlState, Func<Task> action)
    {
        var exception = await Assert.ThrowsAsync<DbUpdateException>(action);
        var postgresException = Assert.IsType<PostgresException>(exception.InnerException);
        Assert.Equal(sqlState, postgresException.SqlState);
    }

    [Fact]
    public async Task Negative_price_is_rejected_by_check_constraint()
    {
        await using var db = PostgresFixture.NewContext(await postgres.CreateDatabaseAsync());

        await AssertSqlStateAsync(CheckViolation, () => TestData.AddProductAsync(db, "ujemna-cena", price: -1m));
    }

    [Fact]
    public async Task Negative_stock_is_rejected_by_check_constraint()
    {
        await using var db = PostgresFixture.NewContext(await postgres.CreateDatabaseAsync());

        await AssertSqlStateAsync(CheckViolation, () => TestData.AddProductAsync(db, "ujemny-stan", stock: -1));
    }

    [Fact]
    public async Task Duplicate_product_slug_is_rejected_by_unique_index()
    {
        var connectionString = await postgres.CreateDatabaseAsync();
        await using (var seed = PostgresFixture.NewContext(connectionString))
            await TestData.AddProductAsync(seed, "ten-sam-slug");

        await using var db = PostgresFixture.NewContext(connectionString);
        await AssertSqlStateAsync(UniqueViolation, () => TestData.AddProductAsync(db, "ten-sam-slug"));
    }

    [Fact]
    public async Task Category_with_products_cannot_be_deleted()
    {
        var connectionString = await postgres.CreateDatabaseAsync();
        await using (var seed = PostgresFixture.NewContext(connectionString))
            await TestData.AddProductAsync(seed, "w-kategorii");

        await using var db = PostgresFixture.NewContext(connectionString);
        db.Categories.Remove(await db.Categories.SingleAsync());

        await AssertSqlStateAsync(ForeignKeyViolation, () => db.SaveChangesAsync());
    }

    [Fact]
    public async Task Order_item_with_zero_quantity_is_rejected()
    {
        var connectionString = await postgres.CreateDatabaseAsync();
        await using var db = PostgresFixture.NewContext(connectionString);
        var product = await TestData.AddProductAsync(db, "zerowa-ilosc");

        db.Orders.Add(new Order
        {
            Email = "a@a.pl",
            CustomerName = "Jan",
            Items = [new OrderItem { Product = product, Quantity = 0, UnitPrice = 10m }]
        });

        await AssertSqlStateAsync(CheckViolation, () => db.SaveChangesAsync());
    }

    [Fact]
    public async Task Deleting_a_product_deletes_its_images()
    {
        var connectionString = await postgres.CreateDatabaseAsync();
        await using (var seed = PostgresFixture.NewContext(connectionString))
        {
            var product = await TestData.AddProductAsync(seed, "ze-zdjeciami");
            product.Images.Add(new ProductImage { Url = "/a.jpg", AltText = "a" });
            await seed.SaveChangesAsync();
        }

        await using var db = PostgresFixture.NewContext(connectionString);
        db.Products.Remove(await db.Products.SingleAsync());
        await db.SaveChangesAsync();

        Assert.Equal(0, await db.ProductImages.CountAsync());
    }

    [Fact]
    public async Task Deleting_a_resource_deletes_its_download_log()
    {
        var connectionString = await postgres.CreateDatabaseAsync();
        await using (var seed = PostgresFixture.NewContext(connectionString))
        {
            var resource = new Resource { Slug = "r", Title = "R", Description = "d", FileName = "r.pdf" };
            resource.Downloads.Add(new ResourceDownload());
            resource.Downloads.Add(new ResourceDownload());
            seed.Resources.Add(resource);
            await seed.SaveChangesAsync();
        }

        await using var db = PostgresFixture.NewContext(connectionString);
        db.Resources.Remove(await db.Resources.SingleAsync());
        await db.SaveChangesAsync();

        Assert.Equal(0, await db.ResourceDownloads.CountAsync());
    }
}
