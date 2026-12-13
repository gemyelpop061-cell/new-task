using Microsoft.EntityFrameworkCore;
using P02_SalesDatabase.Models;

namespace P02_SalesDatabase.Data;

public class SalesContext : DbContext
{
    public DbSet<Product> Products => Set<Product>();

    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Store> Stores => Set<Store>();

    public DbSet<Sale> Sales => Set<Sale>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "Server=(localdb)\\MSSQLLocalDB;Database=SalesDatabase;Trusted_Connection=True;TrustServerCertificate=True");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Sale>()
            .HasOne(s => s.Product)
            .WithMany(p => p.Sales)
            .HasForeignKey(s => s.ProductId);

        modelBuilder.Entity<Sale>()
            .HasOne(s => s.Customer)
            .WithMany(c => c.Sales)
            .HasForeignKey(s => s.CustomerId);

        modelBuilder.Entity<Sale>()
            .HasOne(s => s.Store)
            .WithMany(st => st.Sales)
            .HasForeignKey(s => s.StoreId);

        modelBuilder.Entity<Sale>()
            .Property(s => s.Date)
            .HasDefaultValueSql("GETDATE()");
    }
}

public static class SeedData
{
    public static void Seed(SalesContext context)
    {
        if (context.Products.Any())
            return;

        var random = new Random();

        var products = new List<Product>
        {
            new Product { Name = "Product 1", Quantity = random.Next(1, 50), Price = random.Next(50, 1000) },
            new Product { Name = "Product 2", Quantity = random.Next(1, 50), Price = random.Next(50, 1000) },
            new Product { Name = "Product 3", Quantity = random.Next(1, 50), Price = random.Next(50, 1000) }
        };

        var customers = new List<Customer>
        {
            new Customer { Name = "Customer 1", Email = "c1@test.com", CreditCardNumber = "1111222233334444" },
            new Customer { Name = "Customer 2", Email = "c2@test.com", CreditCardNumber = "5555666677778888" }
        };

        var stores = new List<Store>
        {
            new Store { Name = "Store 1" },
            new Store { Name = "Store 2" }
        };

        context.Products.AddRange(products);
        context.Customers.AddRange(customers);
        context.Stores.AddRange(stores);
        context.SaveChanges();

        var sales = new List<Sale>
        {
            new Sale
            {
                Date = DateTime.Now.AddDays(-random.Next(1, 10)),
                ProductId = products[random.Next(products.Count)].ProductId,
                CustomerId = customers[random.Next(customers.Count)].CustomerId,
                StoreId = stores[random.Next(stores.Count)].StoreId
            },
            new Sale
            {
                Date = DateTime.Now.AddDays(-random.Next(1, 10)),
                ProductId = products[random.Next(products.Count)].ProductId,
                CustomerId = customers[random.Next(customers.Count)].CustomerId,
                StoreId = stores[random.Next(stores.Count)].StoreId
            }
        };

        context.Sales.AddRange(sales);
        context.SaveChanges();
    }
}