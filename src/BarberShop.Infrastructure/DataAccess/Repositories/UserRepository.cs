using BarberShop.Domain.Entities;
using BarberShop.Domain.Repositories.Users;
using Microsoft.EntityFrameworkCore;

namespace BarberShop.Infrastructure.DataAccess.Repositories;

internal class UserRepository : IUserReadOnlyRepository, IUserWriteOnlyRepository, IUserUpdateOnlyRepository
{
    private readonly BarberShopDbContext _dbContext;

    public UserRepository(BarberShopDbContext dbContext) => _dbContext = dbContext;

    public async Task<bool> IsEmailAlreadyInUse(string email) => await _dbContext.Users.AnyAsync(u => u.Email.Equals(email));

    public async Task Add(User user) => await _dbContext.Users.AddAsync(user);

    public async Task<User?> GetUserByEmail(string email)
    {
        return await _dbContext.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email.Equals(email));
    }

    public async Task Delete(User user)
    {
        var currentUser = await _dbContext.Users.FindAsync(user.Id);

        _dbContext.Users.Remove(currentUser!);
    }

    public async Task<User> GetById(long id)
    {
        return await _dbContext.Users.FirstAsync(u => u.Id.Equals(id));
    }

    public void Update(User user) => _dbContext.Users.Update(user);
}
