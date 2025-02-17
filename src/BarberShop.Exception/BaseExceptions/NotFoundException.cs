using System.Net;

namespace BarberShop.Exception.BaseExceptions;

public class NotFoundException : BarberShopException
{
    public override int StatusCode => (int)HttpStatusCode.NotFound;

    public NotFoundException(string message) : base(message)
    {

    }

    public override List<string> GetErrors() => new List<string> { Message };
}
