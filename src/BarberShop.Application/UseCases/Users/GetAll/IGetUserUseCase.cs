using BarberShop.Communication.Responses;

namespace BarberShop.Application.UseCases.Users.GetAll;

public interface IGetUserUseCase
{
    Task<ResponseUserJson> Execute();
}
