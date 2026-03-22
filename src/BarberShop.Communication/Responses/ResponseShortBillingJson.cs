using BarberShop.Communication.Enums;

namespace BarberShop.Communication.Responses;

public class ResponseShortBillingJson
{
    public Guid Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string ServiceName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public BillingStatus Status { get; set; }
}
