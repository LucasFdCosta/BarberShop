using BarberShop.Domain.Enums;

namespace BarberShop.Domain.Entities;

public class ServiceRequest
{
    public long Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime Date { get; set; }
    public PaymentType PaymentType { get; set; }
    public decimal Price { get; set; }

    public long UserId { get; set; }
    public User User { get; set; } = default!;
}
