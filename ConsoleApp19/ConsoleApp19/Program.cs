
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace P02_SalesDatabase.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }

        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(80)]
        [Unicode(false)]
        public string Email { get; set; } = string.Empty;

        public string CreditCardNumber { get; set; } = string.Empty;

        public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    }

    public class Product
    {
        public int ProductId { get; set; }

        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        public float Quantity { get; set; }

        public decimal Price { get; set; }

        [MaxLength(250)]
        public string Description { get; set; } = "No description";

        public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    }

    public class Store
    {
        public int StoreId { get; set; }

        [MaxLength(80)]
        public string Name { get; set; } = string.Empty;

        public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    }

    public class Sale
    {
        public int SaleId { get; set; }

        public DateTime Date { get; set; }

        public int CustomerId { get; set; }

        public int ProductId { get; set; }

        public int StoreId { get; set; }

        public Customer Customer { get; set; } = null!;

        public Product Product { get; set; } = null!;

        public Store Store { get; set; } = null!;
    }
}

namespace P02_SalesDatabase.Data
{
    using P02_SalesDatabase.Models;
    using System.Reflection.Emit;

    public class SalesContext : DbContext
    {
        public DbSet<Customer> Customers => Set<Customer>();

        public DbSet<Product> Products => Set<Product>();

        public DbSet<Store> Stores => Set<Store>();

        public DbSet<Sale> Sales => Set<Sale>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=.;Database=P02_SalesDatabase;Trusted_Connection=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>()
                .Property(c => c.Email)
                .IsUnicode(false);

            modelBuilder.Entity<Product>()
                .Property(p => p.Name)
                .HasMaxLength(50)
                .IsUnicode();

            modelBuilder.Entity<Product>()
                .Property(p => p.Description)
                .HasMaxLength(250)
                .HasDefaultValue("No description");

            modelBuilder.Entity<Sale>()
                .Property(s => s.Date)
                .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<Sale>()
                .HasOne(s => s.Customer)
                .WithMany(c => c.Sales)
                .HasForeignKey(s => s.CustomerId);

            modelBuilder.Entity<Sale>()
                .HasOne(s => s.Product)
                .WithMany(p => p.Sales)
                .HasForeignKey(s => s.ProductId);

            modelBuilder.Entity<Sale>()
                .HasOne(s => s.Store)
                .WithMany(st => st.Sales)
                .HasForeignKey(s => s.StoreId);

            base.OnModelCreating(modelBuilder);
        }
    }

    public static class SeedData
    {
        public static void Seed(SalesContext context)
        {
            if (context.Sales.Any())
                return;

            var random = new Random();

            var customers = new List<Customer>
            {
                new Customer
                {
                    Name = "Ahmed Mohamed",
                    Email = "ahmed@gmail.com",
                    CreditCardNumber = "1234567890123456"
                },
                new Customer
                {
                    Name = "Omar Ali",
                    Email = "omar@gmail.com",
                    CreditCardNumber = "2345678901234567"
                },
                new Customer
                {
                    Name = "Mona Hassan",
                    Email = "mona@gmail.com",
                    CreditCardNumber = "3456789012345678"
                },
                new Customer
                {
                    Name = "Ali Mahmoud",
                    Email = "ali@gmail.com",
                    CreditCardNumber = "4567890123456789"
                },
                new Customer
                {
                    Name = "Sara Ahmed",
                    Email = "sara@gmail.com",
                    CreditCardNumber = "5678901234567890"
                }
            };

            var products = new List<Product>
            {
                new Product
                {
                    Name = "Laptop",
                    Price = 25000,
                    Quantity = 10
                },
                new Product
                {
                    Name = "Mobile",
                    Price = 15000,
                    Quantity = 20
                },
                new Product
                {
                    Name = "Keyboard",
                    Price = 500,
                    Quantity = 30
                },
                new Product
                {
                    Name = "Mouse",
                    Price = 250,
                    Quantity = 40
                },
                new Product
                {
                    Name = "Monitor",
                    Price = 7000,
                    Quantity = 15
                }
            };

            var stores = new List<Store>
            {
                new Store { Name = "Cairo Store" },
                new Store { Name = "Alex Store" },
                new Store { Name = "Giza Store" }
            };

            context.Customers.AddRange(customers);
            context.Products.AddRange(products);
            context.Stores.AddRange(stores);

            context.SaveChanges();

            var sales = new List<Sale>();

            for (int i = 0; i < 30; i++)
            {
                sales.Add(new Sale
                {
                    CustomerId = customers[random.Next(customers.Count)].CustomerId,
                    ProductId = products[random.Next(products.Count)].ProductId,
                    StoreId = stores[random.Next(stores.Count)].StoreId,
                    Date = DateTime.Now.AddDays(-random.Next(1, 365))
                });
            }

            context.Sales.AddRange(sales);
            context.SaveChanges();
        }
    }
}

namespace P02_SalesDatabase
{
    using Microsoft.EntityFrameworkCore;
    using P02_SalesDatabase.Data;

    internal class Program
    {
        static void Main(string[] args)
        {
            using (var context = new SalesContext())
            {
                context.Database.Migrate();

                SeedData.Seed(context);

                var sales = context.Sales
                    .Include(s => s.Customer)
                    .Include(s => s.Product)
                    .Include(s => s.Store)
                    .ToList();

                foreach (var sale in sales)
                {
                    Console.WriteLine(
                        $"{sale.SaleId} , {sale.Customer.Name} , {sale.Product.Name} , {sale.Store.Name} , {sale.Date}");
                }

                Console.WriteLine("--------------------------------");

                var customers = context.Customers.ToList();

                foreach (var customer in customers)
                {
                    Console.WriteLine(
                        $"{customer.CustomerId} , {customer.Name} , {customer.Email} , {customer.CreditCardNumber}");
                }

                Console.WriteLine("--------------------------------");

                var products = context.Products.ToList();

                foreach (var product in products)
                {
                    Console.WriteLine(
                        $"{product.ProductId} , {product.Name} , {product.Price} , {product.Quantity} , {product.Description}");
                }

                Console.WriteLine("--------------------------------");

                var stores = context.Stores.ToList();

                foreach (var store in stores)
                {
                    Console.WriteLine(
                        $"{store.StoreId} , {store.Name}");
                }

                Console.WriteLine("--------------------------------");
                Console.WriteLine("Finished Successfully");
            }
        }
    }
}
