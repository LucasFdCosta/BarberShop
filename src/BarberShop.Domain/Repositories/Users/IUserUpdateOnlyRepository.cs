using BarberShop.Domain.Entities;

namespace BarberShop.Domain.Repositories.Users;

public interface IUserUpdateOnlyRepository
{
    Task<User> GetById(long id);
    void Update(User user);
}
