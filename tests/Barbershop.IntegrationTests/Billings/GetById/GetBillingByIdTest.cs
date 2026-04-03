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

namespace Barbershop.IntegrationTests.Billings.GetById;

public class GetBillingByIdTest : BarberShopClassFixture
{
    private const string METHOD = "/api/Billing";

    [Fact]
    public async Task Success_Should_Return_Billing_By_Id()
    {
        // Arrange
        await using var factory = CreateFactory();
        using var client = CreateApiClient(factory);

        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BarberShopDbContext>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var user = UserFactory.Build();
        await TestDataSeeder.SeedUserAsync(dbContext, user);

        var billing = PrepareBilling(BillingFactory.Build(user.Id));
        await TestDataSeeder.SeedBillingAsync(dbContext, billing);

        var token = new TestJwtTokenBuilder(configuration).GenerateToken(user);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await client.GetAsync($"{METHOD}/{billing.Id}");

        // Assert
        var responseJson = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        responseJson.RootElement.GetProperty("id").GetGuid().ShouldBe(billing.Id);
        responseJson.RootElement.GetProperty("barberName").GetString().ShouldBe(billing.BarberName);
        responseJson.RootElement.GetProperty("customerName").GetString().ShouldBe(billing.CustomerName);
        responseJson.RootElement.GetProperty("serviceName").GetString().ShouldBe(billing.ServiceName);
        responseJson.RootElement.GetProperty("price").GetDecimal().ShouldBe(billing.Price);
        responseJson.RootElement.GetProperty("paymentMethod").GetInt32().ShouldBe((int)billing.PaymentMethod);
        responseJson.RootElement.GetProperty("status").GetInt32().ShouldBe((int)billing.Status);
        responseJson.RootElement.GetProperty("notes").GetString().ShouldBe(billing.Notes);
        responseJson.RootElement.GetProperty("createdAt").GetDateTime().ShouldNotBe(default);
        responseJson.RootElement.GetProperty("updatedAt").GetDateTime().ShouldNotBe(default);
    }

    [Fact]
    public async Task Error_Should_Return_Unauthorized_When_Request_Has_No_Token()
    {
        // Arrange
        await using var factory = CreateFactory();
        using var client = CreateApiClient(factory);

        // Act
        var response = await client.GetAsync($"{METHOD}/{Guid.NewGuid()}");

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
        var response = await client.GetAsync($"{METHOD}/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [ClassData(typeof(CultureInlineDataTest))]
    public async Task Error_Should_Return_NotFound_When_Billing_Does_Not_Exist(string culture)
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
        var response = await client.GetAsync($"{METHOD}/{Guid.NewGuid()}");

        // Assert
        var errors = await GetErrorsAsync(response);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        errors.ShouldContain(GetLocalizedMessage("BILLING_NOT_FOUND", culture));
    }

    [Theory]
    [ClassData(typeof(CultureInlineDataTest))]
    public async Task Error_Should_Return_NotFound_When_Billing_Belongs_To_Another_User(string culture)
    {
        // Arrange
        await using var factory = CreateFactory();
        using var client = CreateApiClient(factory);
        ApplyAcceptLanguageHeader(client, culture);

        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BarberShopDbContext>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

        var loggedUser = UserFactory.Build();
        var anotherUser = UserFactory.Build();
        anotherUser.Id = 2;
        anotherUser.Email = "another-owner@test.com";
        anotherUser.UserIdentifier = Guid.NewGuid();

        await TestDataSeeder.SeedUserAsync(dbContext, loggedUser);
        await TestDataSeeder.SeedUserAsync(dbContext, anotherUser);

        var billing = PrepareBilling(BillingFactory.Build(anotherUser.Id));
        await TestDataSeeder.SeedBillingAsync(dbContext, billing);

        var token = new TestJwtTokenBuilder(configuration).GenerateToken(loggedUser);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await client.GetAsync($"{METHOD}/{billing.Id}");

        // Assert
        var errors = await GetErrorsAsync(response);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        errors.ShouldContain(GetLocalizedMessage("BILLING_NOT_FOUND", culture));
    }
}
