using BarberShop.Communication.Requests;
using Bogus;

namespace CommomTestUtilities.Factories.Requests
{
    public class RequestLoginJsonFactory
    {
        public static RequestLoginJson Build()
        {
            return new Faker<RequestLoginJson>()
                .RuleFor(u => u.Email, faker => faker.Internet.Email())
                .RuleFor(u => u.Password, faker => faker.Internet.Password(prefix: "!Aa1"));
        }
    }
}
