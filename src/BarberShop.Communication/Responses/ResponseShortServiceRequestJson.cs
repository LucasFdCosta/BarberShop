namespace BarberShop.Communication.Responses;

public class ResponseShortServiceRequestJson
{
    public long Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
