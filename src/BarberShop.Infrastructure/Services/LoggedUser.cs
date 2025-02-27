using BarberShop.Domain.Entities;
using BarberShop.Domain.Security.Tokens;
using BarberShop.Domain.Services;
using BarberShop.Infrastructure.DataAccess;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace BarberShop.Infrastructure.Services;

internal class LoggedUser : ILoggedUser
{
    private readonly BarberShopDbContext _dbContext;
    private readonly ITokenProvider _tokenProvider;

    public LoggedUser(BarberShopDbContext dbContext, ITokenProvider tokenProvider)
    {
        _dbContext = dbContext;
        _tokenProvider = tokenProvider;
    }

    public async Task<User> GetUser()
    {
        string token = _tokenProvider.GetToken();

        var tokenHandler = new JwtSecurityTokenHandler();

        var jwtSecurityToken = tokenHandler.ReadJwtToken(token);

        var identifier = jwtSecurityToken.Claims.First(c => c.Type == ClaimTypes.Sid).Value;

        return await _dbContext.Users.AsNoTracking().FirstAsync(u => u.UserIdentifier == Guid.Parse(identifier));
    }
}
