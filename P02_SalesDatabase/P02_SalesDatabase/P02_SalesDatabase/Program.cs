using Microsoft.EntityFrameworkCore;
using P02_SalesDatabase.Data;

namespace P02_SalesDatabase;

public class Program
{
    static void Main(string[] args)
    {
        using var context = new SalesContext();

        context.Database.Migrate();

        SeedData.Seed(context);
    }
}
