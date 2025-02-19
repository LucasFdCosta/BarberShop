using BarberShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BarberShop.Infrastructure.DataAccess;

public class BarberShopDbContext : DbContext
{
    public BarberShopDbContext(DbContextOptions options) : base(options)
    {
        
    }

    public DbSet<Service> Services { get; set; }
}
