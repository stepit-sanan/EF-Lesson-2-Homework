using EF_Lesson_2___Homework.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace EF_Lesson_2___Homework.Context;

internal class EF2HomeWorkDB : DbContext
{
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderDetail> OrderDetails { get; set; }


    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            $"Data Source=LAPTOP-ARLQAJSU;" +
            $"Initial Catalog=EF2HomeWorkDB;" +
            $"Integrated Security=True;" +
            $"Connect Timeout=30;" +
            $"Encrypt=True;" +
            $"Trust Server Certificate=True;"
            );
    }
}
