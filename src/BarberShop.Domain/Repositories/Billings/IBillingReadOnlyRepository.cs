using BarberShop.Domain.Entities;

namespace BarberShop.Domain.Repositories.Billings;

public interface IBillingReadOnlyRepository
{
    Task<List<Billing>> GetAll();
    Task<Billing?> GetById(Guid id);
}
