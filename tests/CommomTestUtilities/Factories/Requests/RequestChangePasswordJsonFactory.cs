using BarberShop.Communication.Requests;
using Bogus;

namespace CommomTestUtilities.Factories.Requests
{
    public class RequestChangePasswordJsonFactory
    {
        public static RequestChangePasswordJson Build()
        {
            return new Faker<RequestChangePasswordJson>()
                .RuleFor(u => u.Password, faker => faker.Internet.Password())
                .RuleFor(u => u.NewPassword, faker => faker.Internet.Password(prefix: "!Aa1"));
        }
    }
}
