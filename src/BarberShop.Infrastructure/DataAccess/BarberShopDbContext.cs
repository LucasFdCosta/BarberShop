using BarberShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BarberShop.Infrastructure.DataAccess;

public class BarberShopDbContext : DbContext
{
    public BarberShopDbContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<Billing> Billings { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Billing>().ToTable("billing");
        modelBuilder.Entity<Billing>(entity =>
        {
            entity.Property(b => b.Id).HasColumnName("id");
            entity.Property(b => b.Date).HasColumnName("date");
            entity.Property(b => b.BarberName).HasColumnName("barber_name");
            entity.Property(b => b.CustomerName).HasColumnName("customer_name");
            entity.Property(b => b.ServiceName).HasColumnName("service_name");
            entity.Property(b => b.Price)
                .HasPrecision(18, 2)
                .HasColumnName("price");
            entity.Property(b => b.PaymentMethod).HasColumnName("payment_method");
            entity.Property(b => b.Status).HasColumnName("status");
            entity.Property(b => b.Notes).HasColumnName("notes");
            entity.Property(b => b.CreatedAt).HasColumnName("created_at");
            entity.Property(b => b.UpdatedAt).HasColumnName("updated_at");
            entity.Property(b => b.UserId).HasColumnName("user_id");
        });

        modelBuilder.Entity<User>().ToTable("user");
        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(u => u.Id).HasColumnName("id");
            entity.Property(u => u.Name).HasColumnName("name");
            entity.Property(u => u.Email).HasColumnName("email");
            entity.Property(u => u.Password).HasColumnName("password");
            entity.Property(u => u.UserIdentifier).HasColumnName("user_identifier");
            entity.Property(u => u.Role).HasColumnName("role");
        });
    }
}
