using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Project.Models;

namespace Tests;

public class ApplicationContextTests
{
    [Fact]
    public void ProductsAndSales_CanBePersistedWithRelatedRecords()
    {
        using var database = new InMemoryDatabase();
        using ApplicationContext context = database.CreateContext();
        var category = new Category { Name = "Инструменты" };
        var product = new Product
        {
            Name = "Молоток",
            Price = 12.50m,
            Amount = 8,
            Category = category
        };
        var sale = new Sale();
        sale.SaleItems.Add(new SaleItem
        {
            Sale = sale,
            Product = product,
            Quantity = 2,
            Price = 12.50m
        });

        context.Sales.Add(sale);
        context.SaveChanges();
        context.ChangeTracker.Clear();

        Sale savedSale = context.Sales
            .Include(item => item.SaleItems)
            .ThenInclude(item => item.Product)
            .ThenInclude(item => item.Category)
            .Single();

        SaleItem savedItem = Assert.Single(savedSale.SaleItems);
        Assert.Equal("Молоток", savedItem.Product.Name);
        Assert.Equal("Инструменты", savedItem.Product.Category.Name);
        Assert.Equal(2, savedItem.Quantity);
        Assert.Equal(12.50m, savedItem.Price);
    }

    [Fact]
    public void SaleItem_DisplayTextIncludesProductQuantityAndPrice()
    {
        var sale = new Sale();
        var item = new SaleItem
        {
            Sale = sale,
            Product = new Product
            {
                Name = "Молоток",
                Category = new Category { Name = "Инструменты" }
            },
            Quantity = 2,
            Price = 12.50m
        };

        Assert.Equal($"Молоток x2 - {12.50m}", item.DisplayText);
    }

    private class InMemoryDatabase : IDisposable
    {
        private readonly SqliteConnection connection = new("Data Source=:memory:");

        public InMemoryDatabase()
        {
            connection.Open();
        }

        public ApplicationContext CreateContext()
        {
            var context = new TestApplicationContext(connection);
            context.Database.EnsureCreated();
            return context;
        }

        public void Dispose()
        {
            connection.Dispose();
        }
    }

    private class TestApplicationContext(SqliteConnection connection) : ApplicationContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite(connection);
        }
    }
}
