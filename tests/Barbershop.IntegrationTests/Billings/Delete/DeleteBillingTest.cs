using BarberShop.Infrastructure.DataAccess;
using Barbershop.IntegrationTests.InlineData;
using Barbershop.IntegrationTests.Infrastructure;
using Barbershop.IntegrationTests.Infrastructure.Authentication;
using CommomTestUtilities.Factories.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using System.Net;
using System.Net.Http.Headers;

namespace Barbershop.IntegrationTests.Billings.Delete;

public class DeleteBillingTest : BarberShopClassFixture
{
    private const string METHOD = "/api/Billing";

    [Fact]
    public async Task Success_Should_Delete_Billing()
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
        var response = await client.DeleteAsync($"{METHOD}/{billing.Id}");

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        await using var assertScope = factory.Services.CreateAsyncScope();
        var assertDbContext = assertScope.ServiceProvider.GetRequiredService<BarberShopDbContext>();
        var billingExists = await assertDbContext.Billings.AnyAsync(b => b.Id == billing.Id);
        billingExists.ShouldBeFalse();
    }

    [Fact]
    public async Task Error_Should_Return_Unauthorized_When_Request_Has_No_Token()
    {
        // Arrange
        await using var factory = CreateFactory();
        using var client = CreateApiClient(factory);

        // Act
        var response = await client.DeleteAsync($"{METHOD}/{Guid.NewGuid()}");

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
        var response = await client.DeleteAsync($"{METHOD}/{Guid.NewGuid()}");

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
        var response = await client.DeleteAsync($"{METHOD}/{Guid.NewGuid()}");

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
        anotherUser.Email = "delete.billing.another@test.com";
        anotherUser.UserIdentifier = Guid.NewGuid();

        await TestDataSeeder.SeedUserAsync(dbContext, loggedUser);
        await TestDataSeeder.SeedUserAsync(dbContext, anotherUser);

        var billing = PrepareBilling(BillingFactory.Build(anotherUser.Id));
        await TestDataSeeder.SeedBillingAsync(dbContext, billing);

        var token = new TestJwtTokenBuilder(configuration).GenerateToken(loggedUser);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await client.DeleteAsync($"{METHOD}/{billing.Id}");

        // Assert
        var errors = await GetErrorsAsync(response);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        errors.ShouldContain(GetLocalizedMessage("BILLING_NOT_FOUND", culture));
    }
}
