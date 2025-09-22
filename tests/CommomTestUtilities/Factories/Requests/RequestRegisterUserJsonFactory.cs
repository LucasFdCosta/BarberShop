using BarberShop.Communication.Requests;
using Bogus;

namespace CommomTestUtilities.Factories.Requests
{
    public class RequestRegisterUserJsonFactory
    {
        public static RequestRegisterUserJson Build()
        {
            return new Faker<RequestRegisterUserJson>()
                .RuleFor(u => u.Name, f => f.Person.FirstName)
                .RuleFor(u => u.Email, (f, u) => f.Internet.Email(u.Name))
                .RuleFor(u => u.Password, f => f.Internet.Password(prefix: "!Aa1"))
                .Generate();
        }
    }
}
