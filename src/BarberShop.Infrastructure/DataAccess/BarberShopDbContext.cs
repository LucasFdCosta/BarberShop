using BarberShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BarberShop.Infrastructure.DataAccess;

public class BarberShopDbContext : DbContext
{
    public BarberShopDbContext(DbContextOptions options) : base(options)
    {
        
    }

    public DbSet<ServiceRequest> ServiceRequests { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ServiceRequest>().ToTable("service_request");
        modelBuilder.Entity<User>().ToTable("user");
    }
}
