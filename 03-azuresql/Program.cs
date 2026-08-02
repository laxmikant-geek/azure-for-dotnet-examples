// Part 3 — EF Core against Azure SQL with retry-on-failure (transient faults are normal in cloud).
using Microsoft.EntityFrameworkCore;

var connectionString = Environment.GetEnvironmentVariable("AZURE_SQL_CONNECTION")
    ?? "Server=tcp:YOUR-SERVER.database.windows.net,1433;Database=appdb;Authentication=Active Directory Default;Encrypt=True;";

var options = new DbContextOptionsBuilder<AppDbContext>()
    .UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure(maxRetryCount: 5))
    .Options;

using var db = new AppDbContext(options);
await db.Database.EnsureCreatedAsync();
db.Products.Add(new Product { Name = "4K monitor", Price = 329.99m });
await db.SaveChangesAsync();
Console.WriteLine($"Products in Azure SQL: {await db.Products.CountAsync()}");

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
}

public class Product
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public decimal Price { get; set; }
}
