using Microsoft.EntityFrameworkCore;
using StoreFlow.Entites;

namespace StoreFlow.Context;

public class StoreContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "Server=localhost,1433;Database=StoreFlowDb;User Id=sa;Password=Lamazuma16052003;TrustServerCertificate=True;"
        );
    }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Order> Orders { get; set; }
    
    public DbSet<Activity> Activities { get; set; }
    public DbSet<Todo> Todos { get; set; } 
}