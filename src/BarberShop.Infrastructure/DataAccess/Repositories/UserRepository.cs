using BarberShop.Domain.Entities;
using BarberShop.Domain.Repositories.Users;
using Microsoft.EntityFrameworkCore;

namespace BarberShop.Infrastructure.DataAccess.Repositories;

internal class UserRepository : IUserReadOnlyRepository
{
    private readonly BarberShopDbContext _dbContext;

    public UserRepository(BarberShopDbContext dbContext) => _dbContext = dbContext;

    public async Task<bool> IsEmailAlreadyInUse(string email)
    {
        return await _dbContext.Users.AnyAsync(u => u.Email.Equals(email));
    }

    public async Task<User?> GetUserByEmail(string email)
    {
        throw new NotImplementedException();
    }
}
