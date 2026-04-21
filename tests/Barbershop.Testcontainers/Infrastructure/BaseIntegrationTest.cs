using BarberShop.Infrastructure.DataAccess;
using Microsoft.Extensions.DependencyInjection;

namespace Barbershop.Testcontainers.Infrastructure;

public abstract class BaseIntegrationTest
    : IClassFixture<IntegrationTestWebAppFactory>, IDisposable
{
    private readonly IServiceScope _scope;
    protected readonly BarberShopDbContext DbContext;

    protected BaseIntegrationTest(IntegrationTestWebAppFactory factory)
    {
        _scope = factory.Services.CreateScope();

        DbContext = _scope.ServiceProvider
            .GetRequiredService<BarberShopDbContext>();
    }

    public void Dispose()
    {
        _scope.Dispose();
        DbContext.Dispose();
    }
}