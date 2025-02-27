namespace BarberShop.Domain.Security.Tokens;

public interface ITokenProvider
{
    string GetToken();
}
