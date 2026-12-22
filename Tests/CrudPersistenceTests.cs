using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Project.Models;

namespace Tests;

public class CrudPersistenceTests
{
    [Fact]
    public void Category_CanBeAddedAndDeleted()
    {
        using var database = new TestDatabase();
        using ApplicationContext context = database.CreateContext();
        var category = new Category { Name = "Инструменты" };

        context.Categories.Add(category);
        context.SaveChanges();
        int categoryId = category.Id;
        context.ChangeTracker.Clear();

        Assert.True(context.Categories.Any(item => item.Id == categoryId));

        context.Categories.Remove(context.Categories.Single(item => item.Id == categoryId));
        context.SaveChanges();
        context.ChangeTracker.Clear();

        Assert.False(context.Categories.Any(item => item.Id == categoryId));
    }

    [Fact]
    public void Product_CanBeAddedAndDeletedWhenNotUsedInSales()
    {
        using var database = new TestDatabase();
        using ApplicationContext context = database.CreateContext();
        var product = new Product
        {
            Name = "Молоток",
            Price = 12.50m,
            Amount = 5,
            Category = new Category { Name = "Инструменты" }
        };

        context.Products.Add(product);
        context.SaveChanges();
        int productId = product.Id;
        context.ChangeTracker.Clear();

        Product savedProduct = context.Products
            .Include(item => item.Category)
            .Single(item => item.Id == productId);
        Assert.Equal("Молоток", savedProduct.Name);
        Assert.Equal("Инструменты", savedProduct.Category.Name);
        Assert.Equal(12.50m, savedProduct.Price);
        Assert.Equal(5, savedProduct.Amount);

        context.Products.Remove(savedProduct);
        context.SaveChanges();
        context.ChangeTracker.Clear();

        Assert.False(context.Products.Any(item => item.Id == productId));
    }

    [Fact]
    public void Sale_CanBeAddedAndDeletedWithItsItems()
    {
        using var database = new TestDatabase();
        using ApplicationContext context = database.CreateContext();
        var product = new Product
        {
            Name = "Молоток",
            Price = 12.50m,
            Amount = 5,
            Category = new Category { Name = "Инструменты" }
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
        int saleId = sale.Id;
        int productId = product.Id;
        context.ChangeTracker.Clear();

        Sale savedSale = context.Sales
            .Include(item => item.SaleItems)
            .Single(item => item.Id == saleId);
        Assert.Equal(2, Assert.Single(savedSale.SaleItems).Quantity);

        context.Sales.Remove(savedSale);
        context.SaveChanges();
        context.ChangeTracker.Clear();

        Assert.False(context.Sales.Any(item => item.Id == saleId));
        Assert.False(context.SaleItems.Any(item => item.SaleId == saleId));
        Assert.True(context.Products.Any(item => item.Id == productId));
    }

    private sealed class TestDatabase : IDisposable
    {
        private readonly SqliteConnection connection = new("Data Source=:memory:");

        public TestDatabase()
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

    private sealed class TestApplicationContext(SqliteConnection connection) : ApplicationContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite(connection);
        }
    }
}
