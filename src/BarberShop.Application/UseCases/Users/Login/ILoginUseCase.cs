using BarberShop.Communication.Requests;
using BarberShop.Communication.Responses;

namespace BarberShop.Application.UseCases.Users.Login;

public interface ILoginUseCase
{
    Task<ResponseUserJson> Execute(RequestLoginJson request);
}
