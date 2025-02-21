using BarberShop.Communication.Requests;
using BarberShop.Communication.Responses;

namespace BarberShop.Application.UseCases.Service;

public interface IRegisterServiceRequestUseCase
{
    ResponseRegisteredServiceRequestJson Execute(RequestServiceRequestJson request);
}
