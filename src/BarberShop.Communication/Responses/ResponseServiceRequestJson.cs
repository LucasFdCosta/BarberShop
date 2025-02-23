using BarberShop.Communication.Enums;

namespace BarberShop.Communication.Responses;
public class ResponseServiceRequestJson
{
    public long Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime Date { get; set; }
    public PaymentType PaymentType { get; set; }
    public decimal Price { get; set; }
}
