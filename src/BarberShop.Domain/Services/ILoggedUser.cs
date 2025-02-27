using BarberShop.Domain.Entities;

namespace BarberShop.Domain.Services;

public interface ILoggedUser
{
    Task<User> GetUser();
}
