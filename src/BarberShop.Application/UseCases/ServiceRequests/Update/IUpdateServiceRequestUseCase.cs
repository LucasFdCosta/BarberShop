using BarberShop.Communication.Requests;

namespace BarberShop.Application.UseCases.ServiceRequests.Update;

public interface IUpdateServiceRequestUseCase
{
    Task Execute(long id, RequestServiceRequestJson request);
}
