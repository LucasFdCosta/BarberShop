using BarberShop.Domain.Entities;

namespace BarberShop.Domain.Repositories.Billings;

public interface IBillingUpdateOnlyRepository
{
    Task<Billing?> GetById(Guid id);
    void Update(Billing billing);
}
