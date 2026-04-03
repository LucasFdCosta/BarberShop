using BarberShop.Domain.Entities;
using BarberShop.Infrastructure.DataAccess;
using Barbershop.IntegrationTests.InlineData;
using Barbershop.IntegrationTests.Infrastructure;
using Barbershop.IntegrationTests.Infrastructure.Authentication;
using CommomTestUtilities.Factories.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using CommBillingStatus = BarberShop.Communication.Enums.BillingStatus;
using CommPaymentMethod = BarberShop.Communication.Enums.PaymentMethod;
using DomainBillingStatus = BarberShop.Domain.Enums.BillingStatus;
using DomainPaymentMethod = BarberShop.Domain.Enums.PaymentMethod;

namespace Barbershop.IntegrationTests.Billings.GetAll;

public class GetAllBillingsTest : BarberShopClassFixture
{
    private const string METHOD = "/api/Billing";

    [Fact]
    public async Task Success_Should_Return_Paginated_Billings_For_Logged_User()
    {
        // Arrange
        await using var factory = CreateFactory();
        using var client = CreateApiClient(factory);

        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BarberShopDbContext>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

        var loggedUser = UserFactory.Build();
        var anotherUser = UserFactory.Build();
        anotherUser.Id = 2;
        anotherUser.Email = "another.user@test.com";
        anotherUser.UserIdentifier = Guid.NewGuid();

        await TestDataSeeder.SeedUserAsync(dbContext, loggedUser);
        await TestDataSeeder.SeedUserAsync(dbContext, anotherUser);

        var firstBilling = PrepareBilling(BillingFactory.Build(loggedUser.Id));
        var secondBilling = PrepareBilling(BillingFactory.Build(loggedUser.Id));
        var anotherUserBilling = PrepareBilling(BillingFactory.Build(anotherUser.Id));

        await TestDataSeeder.SeedBillingAsync(dbContext, firstBilling);
        await TestDataSeeder.SeedBillingAsync(dbContext, secondBilling);
        await TestDataSeeder.SeedBillingAsync(dbContext, anotherUserBilling);

        var token = new TestJwtTokenBuilder(configuration).GenerateToken(loggedUser);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await client.GetAsync(METHOD);

        // Assert
        var responseJson = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        var billings = responseJson.RootElement.GetProperty("billings").EnumerateArray().ToList();
        var returnedIds = billings.Select(b => b.GetProperty("id").GetGuid()).ToList();

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        responseJson.RootElement.GetProperty("count").GetInt32().ShouldBe(2);
        responseJson.RootElement.GetProperty("page").GetInt32().ShouldBe(1);
        responseJson.RootElement.GetProperty("pageSize").GetInt32().ShouldBe(20);
        responseJson.RootElement.GetProperty("totalPages").GetInt32().ShouldBe(1);
        responseJson.RootElement.GetProperty("hasNextPage").GetBoolean().ShouldBeFalse();
        responseJson.RootElement.GetProperty("hasPreviousPage").GetBoolean().ShouldBeFalse();
        billings.Count.ShouldBe(2);
        returnedIds.ShouldContain(firstBilling.Id);
        returnedIds.ShouldContain(secondBilling.Id);
        returnedIds.ShouldNotContain(anotherUserBilling.Id);
    }

    [Fact]
    public async Task Success_Should_Filter_Billings_And_Keep_User_Isolation()
    {
        // Arrange
        await using var factory = CreateFactory();
        using var client = CreateApiClient(factory);

        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BarberShopDbContext>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

        var loggedUser = UserFactory.Build();
        var anotherUser = UserFactory.Build();
        anotherUser.Id = 2;
        anotherUser.Email = "another.billing.user@test.com";
        anotherUser.UserIdentifier = Guid.NewGuid();

        await TestDataSeeder.SeedUserAsync(dbContext, loggedUser);
        await TestDataSeeder.SeedUserAsync(dbContext, anotherUser);

        var matchingBilling = new Billing
        {
            Id = Guid.NewGuid(),
            UserId = loggedUser.Id,
            Date = new DateOnly(2026, 3, 15),
            BarberName = "Lucas",
            CustomerName = "John Customer",
            ServiceName = "Beard Trim",
            Price = 50,
            PaymentMethod = DomainPaymentMethod.Pix,
            Status = DomainBillingStatus.Paid,
            Notes = "match",
            CreatedAt = DateTime.UtcNow.AddDays(-3),
            UpdatedAt = DateTime.UtcNow.AddDays(-1)
        };
        var nonMatchingBilling = new Billing
        {
            Id = Guid.NewGuid(),
            UserId = loggedUser.Id,
            Date = new DateOnly(2026, 3, 10),
            BarberName = "Lucas",
            CustomerName = "Other Customer",
            ServiceName = "Haircut",
            Price = 80,
            PaymentMethod = DomainPaymentMethod.Cash,
            Status = DomainBillingStatus.Paid,
            Notes = string.Empty,
            CreatedAt = DateTime.UtcNow.AddDays(-5),
            UpdatedAt = DateTime.UtcNow.AddDays(-2)
        };
        var anotherUserMatchingBilling = new Billing
        {
            Id = Guid.NewGuid(),
            UserId = anotherUser.Id,
            Date = new DateOnly(2026, 3, 18),
            BarberName = "Lucas",
            CustomerName = "John Customer",
            ServiceName = "Beard Trim",
            Price = 55,
            PaymentMethod = DomainPaymentMethod.Pix,
            Status = DomainBillingStatus.Paid,
            Notes = "other-user",
            CreatedAt = DateTime.UtcNow.AddDays(-4),
            UpdatedAt = DateTime.UtcNow.AddDays(-1)
        };

        await TestDataSeeder.SeedBillingAsync(dbContext, matchingBilling);
        await TestDataSeeder.SeedBillingAsync(dbContext, nonMatchingBilling);
        await TestDataSeeder.SeedBillingAsync(dbContext, anotherUserMatchingBilling);

        var token = new TestJwtTokenBuilder(configuration).GenerateToken(loggedUser);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var query = $"{METHOD}?page=1&pageSize=10&status={(int)CommBillingStatus.Paid}&paymentMethod={(int)CommPaymentMethod.Pix}&customerName=John&sortBy=date&sortDirection=asc";

        // Act
        var response = await client.GetAsync(query);

        // Assert
        var responseJson = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        var billings = responseJson.RootElement.GetProperty("billings").EnumerateArray().ToList();

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        responseJson.RootElement.GetProperty("count").GetInt32().ShouldBe(1);
        billings.Count.ShouldBe(1);
        billings[0].GetProperty("id").GetGuid().ShouldBe(matchingBilling.Id);
        billings[0].GetProperty("customerName").GetString().ShouldBe(matchingBilling.CustomerName);
        billings[0].GetProperty("serviceName").GetString().ShouldBe(matchingBilling.ServiceName);
        billings[0].GetProperty("price").GetDecimal().ShouldBe(matchingBilling.Price);
        billings[0].GetProperty("status").GetInt32().ShouldBe((int)CommBillingStatus.Paid);
    }

    [Fact]
    public async Task Error_Should_Return_Unauthorized_When_Request_Has_No_Token()
    {
        // Arrange
        await using var factory = CreateFactory();
        using var client = CreateApiClient(factory);

        // Act
        var response = await client.GetAsync(METHOD);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Error_Should_Return_Unauthorized_When_Token_Is_Invalid()
    {
        // Arrange
        await using var factory = CreateFactory();
        using var client = CreateApiClient(factory);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "invalid-token");

        // Act
        var response = await client.GetAsync(METHOD);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [ClassData(typeof(CultureInlineDataTest))]
    public async Task Error_Should_Return_BadRequest_When_Page_Is_Invalid(string culture)
    {
        // Arrange
        await using var factory = CreateFactory();
        using var client = CreateApiClient(factory);
        ApplyAcceptLanguageHeader(client, culture);

        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BarberShopDbContext>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var user = UserFactory.Build();
        await TestDataSeeder.SeedUserAsync(dbContext, user);

        var token = new TestJwtTokenBuilder(configuration).GenerateToken(user);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await client.GetAsync($"{METHOD}?page=0");

        // Assert
        var errors = await GetErrorsAsync(response);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        errors.ShouldContain(GetLocalizedMessage("INVALID_BILLINGS_PAGE", culture));
    }
}
