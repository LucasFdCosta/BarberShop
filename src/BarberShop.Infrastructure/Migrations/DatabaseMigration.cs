using BarberShop.Infrastructure.DataAccess;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BarberShop.Infrastructure.Migrations;

public static class DatabaseMigration
{
    public async static Task MigrateDatabaseAsync(IServiceProvider serviceProvider)
    {
        var dbContext = serviceProvider.GetRequiredService<BarberShopDbContext>();

        await dbContext.Database.MigrateAsync();
    }
}
