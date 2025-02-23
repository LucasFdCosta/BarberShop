using BarberShop.Communication.Responses;

namespace BarberShop.Application.UseCases.ServiceRequests.GetAll;

public interface IGetAllServiceRequestsUseCase
{
    Task<ResponseServiceRequestsJson> Execute();
}
