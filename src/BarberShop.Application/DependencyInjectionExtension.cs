using BarberShop.Application.Mapping;
using BarberShop.Application.UseCases.ServiceRequests.Delete;
using BarberShop.Application.UseCases.ServiceRequests.GetAll;
using BarberShop.Application.UseCases.ServiceRequests.GetById;
using BarberShop.Application.UseCases.ServiceRequests.Register;
using BarberShop.Application.UseCases.ServiceRequests.Update;
using BarberShop.Application.UseCases.Users.ChangePassword;
using BarberShop.Application.UseCases.Users.Delete;
using BarberShop.Application.UseCases.Users.GetAll;
using BarberShop.Application.UseCases.Users.Login;
using BarberShop.Application.UseCases.Users.Register;
using BarberShop.Application.UseCases.Users.Update;
using Microsoft.Extensions.DependencyInjection;

namespace BarberShop.Application;

public static class DependencyInjectionExtension
{
    public static void AddApplication(this IServiceCollection services)
    {
        AddAutoMapper(services);
        AddUseCases(services);
    }

    private static void AddAutoMapper(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(AutoMapping));
    }

    private static void AddUseCases(this IServiceCollection services)
    {
        services.AddScoped<IRegisterServiceRequestUseCase, RegisterServiceRequestUseCase>();
        services.AddScoped<IGetAllServiceRequestsUseCase, GetAllServiceRequestsUseCase>();
        services.AddScoped<IGetServiceRequestByIdUseCase, GetServiceRequestByIdUseCase>();
        services.AddScoped<IUpdateServiceRequestUseCase, UpdateServiceRequestUseCase>();
        services.AddScoped<IDeleteServiceRequestUseCase, DeleteServiceRequestUseCase>();

        services.AddScoped<IRegisterUserUseCase, RegisterUserUseCase>();
        services.AddScoped<ILoginUseCase, LoginUseCase>();
        services.AddScoped<IGetUserUseCase, GetUserUseCase>();
        services.AddScoped<IUpdateUserUseCase, UpdateUserUseCase>();
        services.AddScoped<IChangePasswordUseCase, ChangePasswordUseCase>();
        services.AddScoped<IDeleteUserUseCase, DeleteUserUseCase>();
    }
}
