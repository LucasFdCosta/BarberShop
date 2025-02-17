using BarberShop.Communication.Requests;
using BarberShop.Communication.Responses;

namespace BarberShop.Application.UseCases.Service;

public interface IRegisterServiceUseCase
{
    ResponseRegisteredServiceJson Execute(RequestServiceJson request);
}
