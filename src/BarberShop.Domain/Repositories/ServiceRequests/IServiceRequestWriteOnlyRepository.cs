using BarberShop.Domain.Entities;

namespace BarberShop.Domain.Repositories.ServiceRequests;

public interface IServiceRequestWriteOnlyRepository
{
    Task Add(ServiceRequest serviceRequest);
    Task Delete(long id);
}
