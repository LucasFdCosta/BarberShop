using BarberShop.Domain.Entities;

namespace BarberShop.Domain.Security.Tokens;

public interface IAccessTokenGenerator
{
    string GenerateToken(User user);
}
