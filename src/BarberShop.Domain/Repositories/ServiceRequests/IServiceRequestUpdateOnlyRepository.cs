using BarberShop.Domain.Entities;

namespace BarberShop.Domain.Repositories.ServiceRequests;

public interface IServiceRequestUpdateOnlyRepository
{
    Task<ServiceRequest?> GetById(long id);
    void Update(ServiceRequest expense);
}
