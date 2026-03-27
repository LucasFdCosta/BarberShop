using BarberShop.Domain.Entities;
using BarberShop.Domain.Enums;
using Bogus;

namespace CommomTestUtilities.Factories.Entities
{
    public class BillingFactory
    {
        public static List<Billing> Collection(User user, uint count = 2)
        {
            var list = new List<Billing>();

            if (count == 0) count = 1;

            for (var i = 0; i < count; i++)
            {
                var billing = Build(user.Id);
                billing.Id = Guid.NewGuid();

                list.Add(billing);
            }

            return list;
        }

        public static Billing Build(long userId = 1)
        {
            return new Faker<Billing>()
                .RuleFor(b => b.Id, _ => Guid.NewGuid())
                .RuleFor(b => b.Date, faker => DateOnly.FromDateTime(faker.Date.Recent(10, DateTime.UtcNow)))
                .RuleFor(b => b.BarberName, faker => faker.Person.FirstName)
                .RuleFor(b => b.CustomerName, faker => faker.Person.FullName)
                .RuleFor(b => b.ServiceName, faker => faker.Commerce.ProductName())
                .RuleFor(b => b.Price, faker => faker.Random.Decimal(1, 500))
                .RuleFor(b => b.PaymentMethod, faker => faker.PickRandom<PaymentMethod>())
                .RuleFor(b => b.Status, faker => faker.PickRandom<BillingStatus>())
                .RuleFor(b => b.Notes, faker => faker.Lorem.Sentence())
                .RuleFor(b => b.CreatedAt, faker => faker.Date.Recent(30, DateTime.UtcNow.AddDays(-1)))
                .RuleFor(b => b.UpdatedAt, faker => faker.Date.Recent(5, DateTime.UtcNow))
                .RuleFor(b => b.UserId, _ => userId)
                .RuleFor(b => b.User, _ => UserFactory.Build());
        }
    }
}
