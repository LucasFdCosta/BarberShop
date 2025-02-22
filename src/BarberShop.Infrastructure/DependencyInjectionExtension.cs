using BarberShop.Domain.Repositories;
using BarberShop.Domain.Repositories.ServiceRequests;
using BarberShop.Infrastructure.DataAccess;
using BarberShop.Infrastructure.DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BarberShop.Infrastructure;

public static class DependencyInjectionExtension
{
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        AddDbContext(services, configuration);
        AddRepositories(services);
    }

    private static void AddRepositories(IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IServiceRequestReadOnlyRepository, ServiceRequestRepository>();
        services.AddScoped<IServiceRequestWriteOnlyRepository, ServiceRequestRepository>();
        services.AddScoped<IServiceRequestUpdateOnlyRepository, ServiceRequestRepository>();
    }

    private static void AddDbContext(IServiceCollection services, IConfiguration configuration)
    {
        var connString = configuration.GetConnectionString("DefaultConnection");

        var serverVersion = ServerVersion.AutoDetect(connString);

        services.AddDbContext<BarberShopDbContext>(config => config.UseMySql(connString, serverVersion));
    }
}
