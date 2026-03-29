using BarberShop.Communication.Enums;

namespace BarberShop.Communication.Requests;

public class RequestFilterBillingsJson
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string SortBy { get; set; } = "id";
    public string SortDirection { get; set; } = "desc";
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public BillingStatus? Status { get; set; }
    public PaymentMethod? PaymentMethod { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string BarberName { get; set; } = string.Empty;
    public string ServiceName { get; set; } = string.Empty;
}
