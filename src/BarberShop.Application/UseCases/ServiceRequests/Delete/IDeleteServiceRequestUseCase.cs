namespace BarberShop.Application.UseCases.ServiceRequests.Delete;

public interface IDeleteServiceRequestUseCase
{
    Task Execute(long id);
}
