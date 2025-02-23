using BarberShop.Communication.Requests;
using BarberShop.Communication.Responses;

namespace BarberShop.Application.UseCases.ServiceRequests.Register;

public interface IRegisterServiceRequestUseCase
{
    Task<ResponseRegisteredServiceRequestJson> Execute(RequestServiceRequestJson request);
}
