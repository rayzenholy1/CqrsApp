using Microsoft.EntityFrameworkCore;
using CqrsApp.Data;
using CqrsApp.Models;

namespace CqrsApp.Tests.Products;

public abstract class HandlerTestBase : IDisposable
{
    protected readonly AppDbContext Db;

    protected HandlerTestBase()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        Db = new AppDbContext(options);
        Db.Database.EnsureCreated();
    }

    protected async Task<Product> SeedProductAsync(
        string name        = "Test Product",
        decimal price      = 99.99m,
        int stock          = 10,
        string? category   = null,
        string? description = null)
    {
        var product = new Product
        {
            Name        = name,
            Description = description,
            Price       = price,
            Stock       = stock,
            Category    = category,
            CreatedAt   = DateTime.UtcNow
        };
        Db.Products.Add(product);
        await Db.SaveChangesAsync();
        return product;
    }

    public void Dispose() => Db.Dispose();
}
