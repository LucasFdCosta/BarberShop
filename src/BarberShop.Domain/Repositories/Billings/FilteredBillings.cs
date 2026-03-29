using BarberShop.Domain.Entities;

namespace BarberShop.Domain.Repositories.Billings;

public class FilteredBillings
{
    public List<Billing> Billings { get; set; } = [];
    public int Count { get; set; }
}
