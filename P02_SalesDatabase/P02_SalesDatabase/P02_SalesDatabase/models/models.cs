using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace P02_SalesDatabase.Models;

public class Product
{
    public int ProductId { get; set; }

    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    public double Quantity { get; set; }

    public decimal Price { get; set; }

    [MaxLength(250)]
    public string Description { get; set; } = "No description";

    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}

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

    public int ProductId { get; set; }

    public Product Product { get; set; } = null!;

    public int CustomerId { get; set; }

    public Customer Customer { get; set; } = null!;

    public int StoreId { get; set; }

    public Store Store { get; set; } = null!;
}