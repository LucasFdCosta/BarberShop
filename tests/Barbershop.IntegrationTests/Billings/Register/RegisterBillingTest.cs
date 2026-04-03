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
using System.Text.Json;

namespace Barbershop.IntegrationTests.Billings.Register;

public class RegisterBillingTest : BarberShopClassFixture
{
    private const string METHOD = "/api/Billing";

    [Fact]
    public async Task Success_Should_Register_Billing()
    {
        // Arrange
        await using var factory = CreateFactory();
        using var client = CreateApiClient(factory);

        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BarberShopDbContext>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var user = UserFactory.Build();
        await TestDataSeeder.SeedUserAsync(dbContext, user);

        var token = new TestJwtTokenBuilder(configuration).GenerateToken(user);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var request = RequestBillingJsonFactory.Build();
        request.Notes = null;

        // Act
        var response = await client.PostAsJsonAsync(METHOD, request);

        // Assert
        var responseJson = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        var billingId = responseJson.RootElement.GetProperty("id").GetGuid();

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        billingId.ShouldNotBe(Guid.Empty);

        await using var assertScope = factory.Services.CreateAsyncScope();
        var assertDbContext = assertScope.ServiceProvider.GetRequiredService<BarberShopDbContext>();
        var billing = await assertDbContext.Billings.AsNoTracking().SingleAsync(b => b.Id == billingId);

        billing.UserId.ShouldBe(user.Id);
        billing.Date.ShouldBe(request.Date);
        billing.BarberName.ShouldBe(request.BarberName);
        billing.CustomerName.ShouldBe(request.CustomerName);
        billing.ServiceName.ShouldBe(request.ServiceName);
        billing.Price.ShouldBe(request.Price);
        billing.PaymentMethod.ShouldBe((DomainPaymentMethod)request.PaymentMethod);
        billing.Status.ShouldBe((DomainBillingStatus)request.Status);
        billing.Notes.ShouldBe(string.Empty);
        billing.CreatedAt.ShouldNotBe(default);
        billing.UpdatedAt.ShouldNotBe(default);
    }

    [Fact]
    public async Task Error_Should_Return_Unauthorized_When_Request_Has_No_Token()
    {
        // Arrange
        await using var factory = CreateFactory();
        using var client = CreateApiClient(factory);
        var request = RequestBillingJsonFactory.Build();

        // Act
        var response = await client.PostAsJsonAsync(METHOD, request);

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
        var response = await client.PostAsJsonAsync(METHOD, request);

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

        var token = new TestJwtTokenBuilder(configuration).GenerateToken(user);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var request = RequestBillingJsonFactory.Build();
        request.Date = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1));

        // Act
        var response = await client.PostAsJsonAsync(METHOD, request);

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

        var token = new TestJwtTokenBuilder(configuration).GenerateToken(user);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var request = RequestBillingJsonFactory.Build();
        request.Status = CommBillingStatus.Canceled;
        request.Price = 10;

        // Act
        var response = await client.PostAsJsonAsync(METHOD, request);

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

        var token = new TestJwtTokenBuilder(configuration).GenerateToken(user);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var request = RequestBillingJsonFactory.Build();
        request.Notes = new string('a', 501);

        // Act
        var response = await client.PostAsJsonAsync(METHOD, request);

        // Assert
        var errors = await GetErrorsAsync(response);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        errors.ShouldContain(GetLocalizedMessage("NOTES_MUST_CONTAIN_NO_MORE_THAN_500_CHARACTERS", culture));
    }
}
