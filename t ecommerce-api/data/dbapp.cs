using Microsoft.EntityFrameworkCore;
using t_ecommerce_api_.Properties;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<user1> Users { get; set; }
}

