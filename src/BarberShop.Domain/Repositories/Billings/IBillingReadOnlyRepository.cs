using BarberShop.Domain.Entities;

namespace BarberShop.Domain.Repositories.Billings;

public interface IBillingReadOnlyRepository
{
    Task<FilteredBillings> Filter(FilterBillingsRequest request);
    Task<Billing?> GetById(Guid id);
    Task<List<Billing>> FilterByMonth(User user, DateOnly date);
}
