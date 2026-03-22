using BarberShop.Domain.Entities;

namespace BarberShop.Domain.Repositories.Billings;

public interface IBillingWriteOnlyRepository
{
    Task Add(Billing billing);
    Task Delete(Guid id);
}
