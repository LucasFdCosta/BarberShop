using BarberShop.Domain.Entities;
using BarberShop.Domain.Enums;
using Bogus;
using CommomTestUtilities.Factories.Cryptography;

namespace CommomTestUtilities.Factories.Entities
{
    public class UserFactory
    {
        public static User Build(string role = Roles.USER)
        {
            var passwordEncrypter = new PasswordEncrypterFactory().Build();

            var user = new Faker<User>()
                .RuleFor(u => u.Id, _ => 1)
                .RuleFor(u => u.Name, faker => faker.Person.FirstName)
                .RuleFor(u => u.Email, (faker, user) => faker.Internet.Email(user.Name))
                .RuleFor(u => u.Password, (_, user) => passwordEncrypter.Encrypt(user.Name))
                .RuleFor(u => u.UserIdentifier, _ => Guid.NewGuid())
                .RuleFor(u => u.Role, _ => role);

            return user;
        }
    }
}
