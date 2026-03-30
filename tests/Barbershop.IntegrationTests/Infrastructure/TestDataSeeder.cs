using BarberShop.Domain.Entities;
using BarberShop.Infrastructure.DataAccess;

namespace Barbershop.IntegrationTests.Infrastructure;

public static class TestDataSeeder
{
    public static async Task SeedUserAsync(BarberShopDbContext dbContext, User user)
    {
        await dbContext.Users.AddAsync(user);
        await dbContext.SaveChangesAsync();
    }

    public static async Task SeedBillingAsync(BarberShopDbContext dbContext, Billing billing)
    {
        await dbContext.Billings.AddAsync(billing);
        await dbContext.SaveChangesAsync();
    }
}
