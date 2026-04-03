using CommBillingStatus = BarberShop.Communication.Enums.BillingStatus;
using DomainBillingStatus = BarberShop.Domain.Enums.BillingStatus;
using DomainPaymentMethod = BarberShop.Domain.Enums.PaymentMethod;
using BarberShop.Infrastructure.DataAccess;
using Barbershop.IntegrationTests.InlineData;
using Barbershop.IntegrationTests.Infrastructure;
using Barbershop.IntegrationTests.Infrastructure.Authentication;
using CommomTestUtilities.Factories.Entities;
using CommomTestUtilities.Factories.Requests;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Barbershop.IntegrationTests.Billings.Update;

public class UpdateBillingTest : BarberShopClassFixture
{
    private const string METHOD = "/api/Billing";

    [Fact]
    public async Task Success_Should_Update_Billing()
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
        var originalUpdatedAt = billing.UpdatedAt;

        var token = new TestJwtTokenBuilder(configuration).GenerateToken(user);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var request = RequestBillingJsonFactory.Build();
        request.Notes = null;

        // Act
        var response = await client.PutAsJsonAsync($"{METHOD}/{billing.Id}", request);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        await using var assertScope = factory.Services.CreateAsyncScope();
        var assertDbContext = assertScope.ServiceProvider.GetRequiredService<BarberShopDbContext>();
        var updatedBilling = await assertDbContext.Billings.AsNoTracking().SingleAsync(b => b.Id == billing.Id);

        updatedBilling.UserId.ShouldBe(user.Id);
        updatedBilling.Date.ShouldBe(request.Date);
        updatedBilling.BarberName.ShouldBe(request.BarberName);
        updatedBilling.CustomerName.ShouldBe(request.CustomerName);
        updatedBilling.ServiceName.ShouldBe(request.ServiceName);
        updatedBilling.Price.ShouldBe(request.Price);
        updatedBilling.PaymentMethod.ShouldBe((DomainPaymentMethod)request.PaymentMethod);
        updatedBilling.Status.ShouldBe((DomainBillingStatus)request.Status);
        updatedBilling.Notes.ShouldBe(string.Empty);
        updatedBilling.UpdatedAt.ShouldBeGreaterThan(originalUpdatedAt);
    }

    [Fact]
    public async Task Error_Should_Return_Unauthorized_When_Request_Has_No_Token()
    {
        // Arrange
        await using var factory = CreateFactory();
        using var client = CreateApiClient(factory);
        var request = RequestBillingJsonFactory.Build();

        // Act
        var response = await client.PutAsJsonAsync($"{METHOD}/{Guid.NewGuid()}", request);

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
        var request = RequestBillingJsonFactory.Build();

        // Act
        var response = await client.PutAsJsonAsync($"{METHOD}/{Guid.NewGuid()}", request);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [ClassData(typeof(CultureInlineDataTest))]
    public async Task Error_Should_Return_BadRequest_When_Date_Is_In_The_Future(string culture)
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

        var billing = PrepareBilling(BillingFactory.Build(user.Id));
        await TestDataSeeder.SeedBillingAsync(dbContext, billing);

        var token = new TestJwtTokenBuilder(configuration).GenerateToken(user);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var request = RequestBillingJsonFactory.Build();
        request.Date = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1));

        // Act
        var response = await client.PutAsJsonAsync($"{METHOD}/{billing.Id}", request);

        // Assert
        var errors = await GetErrorsAsync(response);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        errors.ShouldContain(GetLocalizedMessage("BILLING_MUST_NOT_BE_LATER_THAN_TODAY", culture));
    }

    [Theory]
    [ClassData(typeof(CultureInlineDataTest))]
    public async Task Error_Should_Return_BadRequest_When_Canceled_Billing_Has_Non_Zero_Price(string culture)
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

        var billing = PrepareBilling(BillingFactory.Build(user.Id));
        await TestDataSeeder.SeedBillingAsync(dbContext, billing);

        var token = new TestJwtTokenBuilder(configuration).GenerateToken(user);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var request = RequestBillingJsonFactory.Build();
        request.Status = CommBillingStatus.Canceled;
        request.Price = 10;

        // Act
        var response = await client.PutAsJsonAsync($"{METHOD}/{billing.Id}", request);

        // Assert
        var errors = await GetErrorsAsync(response);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        errors.ShouldContain(GetLocalizedMessage("CANCELED_BILLING_PRICE_MUST_BE_ZERO", culture));
    }

    [Theory]
    [ClassData(typeof(CultureInlineDataTest))]
    public async Task Error_Should_Return_BadRequest_When_Notes_Are_Too_Long(string culture)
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

        var billing = PrepareBilling(BillingFactory.Build(user.Id));
        await TestDataSeeder.SeedBillingAsync(dbContext, billing);

        var token = new TestJwtTokenBuilder(configuration).GenerateToken(user);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var request = RequestBillingJsonFactory.Build();
        request.Notes = new string('a', 501);

        // Act
        var response = await client.PutAsJsonAsync($"{METHOD}/{billing.Id}", request);

        // Assert
        var errors = await GetErrorsAsync(response);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        errors.ShouldContain(GetLocalizedMessage("NOTES_MUST_CONTAIN_NO_MORE_THAN_500_CHARACTERS", culture));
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

        var request = RequestBillingJsonFactory.Build();

        // Act
        var response = await client.PutAsJsonAsync($"{METHOD}/{Guid.NewGuid()}", request);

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
        anotherUser.Email = "billing.another.owner@test.com";
        anotherUser.UserIdentifier = Guid.NewGuid();

        await TestDataSeeder.SeedUserAsync(dbContext, loggedUser);
        await TestDataSeeder.SeedUserAsync(dbContext, anotherUser);

        var billing = PrepareBilling(BillingFactory.Build(anotherUser.Id));
        await TestDataSeeder.SeedBillingAsync(dbContext, billing);

        var token = new TestJwtTokenBuilder(configuration).GenerateToken(loggedUser);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var request = RequestBillingJsonFactory.Build();

        // Act
        var response = await client.PutAsJsonAsync($"{METHOD}/{billing.Id}", request);

        // Assert
        var errors = await GetErrorsAsync(response);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        errors.ShouldContain(GetLocalizedMessage("BILLING_NOT_FOUND", culture));
    }
}
