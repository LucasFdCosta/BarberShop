namespace BarberShop.Communication.Responses;

public class ResponseBillingsJson
{
    public int Count { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
    public bool HasNextPage { get; set; }
    public bool HasPreviousPage { get; set; }
    public List<ResponseShortBillingJson> Billings { get; set; } = [];
}
