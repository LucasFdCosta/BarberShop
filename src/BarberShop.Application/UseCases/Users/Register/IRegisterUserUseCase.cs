using BarberShop.Communication.Requests;
using BarberShop.Communication.Responses;

namespace BarberShop.Application.UseCases.Users.Register;

public interface IRegisterUserUseCase
{
    Task<ResponseUserAuthJson> Execute(RequestRegisterUserJson request);
}
