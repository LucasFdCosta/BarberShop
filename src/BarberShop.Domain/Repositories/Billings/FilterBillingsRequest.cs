using BarberShop.Domain.Enums;

namespace BarberShop.Domain.Repositories.Billings;

public class FilterBillingsRequest
{
    public long UserId { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public string SortBy { get; set; } = string.Empty;
    public bool OrderAscending { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public BillingStatus? Status { get; set; }
    public PaymentMethod? PaymentMethod { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string BarberName { get; set; } = string.Empty;
    public string ServiceName { get; set; } = string.Empty;
}
