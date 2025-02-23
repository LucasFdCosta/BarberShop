using BarberShop.Communication.Responses;

namespace BarberShop.Application.UseCases.ServiceRequests.GetById;

public interface IGetServiceRequestByIdUseCase
{
    Task<ResponseServiceRequestJson> Execute(long id);
}
