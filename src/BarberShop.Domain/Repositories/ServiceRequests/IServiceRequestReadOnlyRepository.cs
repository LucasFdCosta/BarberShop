using BarberShop.Domain.Entities;

namespace BarberShop.Domain.Repositories.ServiceRequests;

public interface IServiceRequestReadOnlyRepository
{
    Task<List<ServiceRequest>> GetAll();
    Task<ServiceRequest?> GetById(long id);
}
