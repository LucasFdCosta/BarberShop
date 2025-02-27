using BarberShop.Domain.Security.Tokens;

namespace BarberShop.API.Token;

public class HttpContextToken : ITokenProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpContextToken(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string GetToken()
    {
        var authorization = _httpContextAccessor.HttpContext!.Request.Headers["Authorization"].ToString();

        return authorization["Bearer ".Length..].Trim();
    }
}
