using BarberShop.Communication.Requests;

namespace BarberShop.Application.UseCases.Users.Update;

public interface IUpdateUserUseCase
{
    Task Execute(RequestUpdateUserJson request);
}
