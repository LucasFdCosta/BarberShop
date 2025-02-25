using System.Net;

namespace BarberShop.Exception.BaseExceptions;

public class InvalidLoginException : BarberShopException
{
    public InvalidLoginException() : base(ResourceErrorMessages.INVALID_LOGIN_CREDENTIALS)
    {
    }

    public override int StatusCode => (int)HttpStatusCode.Unauthorized;

    public override List<string> GetErrors()
    {
        return [Message];
    }
}
