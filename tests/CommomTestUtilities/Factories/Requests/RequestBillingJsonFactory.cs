using BarberShop.Communication.Enums;
using BarberShop.Communication.Requests;
using Bogus;

namespace CommomTestUtilities.Factories.Requests
{
    public class RequestBillingJsonFactory
    {
        public static RequestBillingJson Build()
        {
            return new Faker<RequestBillingJson>()
                .RuleFor(b => b.Date, faker => DateOnly.FromDateTime(faker.Date.Recent(10, DateTime.UtcNow)))
                .RuleFor(b => b.BarberName, faker => faker.Person.FirstName)
                .RuleFor(b => b.CustomerName, faker => faker.Person.FullName)
                .RuleFor(b => b.ServiceName, faker => faker.Commerce.ProductName())
                .RuleFor(b => b.Price, faker => faker.Random.Decimal(1, 500))
                .RuleFor(b => b.PaymentMethod, faker => faker.PickRandom<PaymentMethod>())
                .RuleFor(b => b.Status, _ => BillingStatus.Paid)
                .RuleFor(b => b.Notes, faker => faker.Lorem.Sentence());
        }
    }
}
