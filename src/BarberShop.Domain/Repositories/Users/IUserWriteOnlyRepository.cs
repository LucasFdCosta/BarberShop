using BarberShop.Domain.Entities;

namespace BarberShop.Domain.Repositories.Users;

public interface IUserWriteOnlyRepository
{
    Task Add(User user);
    Task Delete(User user);
}
