using Microsoft.EntityFrameworkCore;
using ShopCore.Api.Models;

namespace ShopCore.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Starter products written into the notebook by the first migration.
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Pen", Price = 20 },
            new Product { Id = 2, Name = "Book", Price = 150 });
    }
}