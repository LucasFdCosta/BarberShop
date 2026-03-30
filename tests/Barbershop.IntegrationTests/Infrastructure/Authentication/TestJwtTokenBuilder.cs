using BarberShop.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Barbershop.IntegrationTests.Infrastructure.Authentication;

public class TestJwtTokenBuilder
{
    private readonly uint _tokenValidityInMinutes;
    private readonly string _signingKey;

    public TestJwtTokenBuilder(IConfiguration configuration)
    {
        _tokenValidityInMinutes = configuration.GetValue<uint>("Settings:Jwt:TokenValidityInMinutes");
        _signingKey = configuration.GetValue<string>("Settings:Jwt:SigningKey")!;
    }

    public string GenerateToken(User user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, user.Name),
            new(ClaimTypes.Sid, user.UserIdentifier.ToString()),
            new(ClaimTypes.Role, user.Role)
        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Expires = DateTime.UtcNow.AddMinutes(_tokenValidityInMinutes),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_signingKey)),
                SecurityAlgorithms.HmacSha256),
            Subject = new ClaimsIdentity(claims)
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var securityToken = tokenHandler.CreateToken(tokenDescriptor);

        return tokenHandler.WriteToken(securityToken);
    }
}
