using BarberShop.Domain.Entities;

namespace BarberShop.Domain.Repositories.Users;

public interface IUserReadOnlyRepository
{
    Task<bool> IsEmailAlreadyInUse(string email);
    Task<User?> GetUserByEmail(string email);
}
