using BarberShop.Communication.Enums;

namespace BarberShop.Communication.Requests;

public class RequestServiceRequestJson
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public PaymentType PaymentType { get; set; }
    public decimal Price { get; set; }
}
