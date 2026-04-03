using BarberShop.Infrastructure.DataAccess;
using Barbershop.IntegrationTests.InlineData;
using Barbershop.IntegrationTests.Infrastructure;
using CommomTestUtilities.Factories.Requests;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using System.Text.Json;
using System.Net.Http.Json;

namespace Barbershop.IntegrationTests.Users.Register;

public class RegisterUserTest : BarberShopClassFixture
{
    private const string METHOD = "/api/User";

    [Fact]
    public async Task Success_Should_Register_User()
    {
        // Arrange
        await using var factory = CreateFactory();
        using var client = CreateApiClient(factory);
        var request = RequestRegisterUserJsonFactory.Build();

        // Act
        var response = await client.PostAsJsonAsync(METHOD, request);

        // Assert
        var body = await response.Content.ReadAsStreamAsync();
        var parsedResponse = await JsonDocument.ParseAsync(body);

        response.StatusCode.ShouldBe(System.Net.HttpStatusCode.Created);
        parsedResponse.RootElement.GetProperty("name").GetString().ShouldBe(request.Name);
        parsedResponse.RootElement.GetProperty("token").GetString().ShouldNotBeNullOrWhiteSpace();

        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BarberShopDbContext>();
        var user = await dbContext.Users.SingleAsync(u => u.Email == request.Email);

        user.ShouldNotBeNull();
        user.Name.ShouldBe(request.Name);
        user.Email.ShouldBe(request.Email);
        user.Password.ShouldNotBe(request.Password);
        user.UserIdentifier.ShouldNotBe(Guid.Empty);
    }

    [Theory]
    [ClassData(typeof(CultureInlineDataTest))]
    public async Task Error_Should_Return_BadRequest_When_Email_Is_Already_Registered(string culture)
    {
        // Arrange
        await using var factory = CreateFactory();
        using var client = CreateApiClient(factory);
        var request = RequestRegisterUserJsonFactory.Build();
        ApplyAcceptLanguageHeader(client, culture);

        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BarberShopDbContext>();
        await client.PostAsJsonAsync(METHOD, request);

        // Act
        var response = await client.PostAsJsonAsync(METHOD, request);

        // Assert
        var errors = await GetErrorsAsync(response);

        response.StatusCode.ShouldBe(System.Net.HttpStatusCode.BadRequest);
        errors.ShouldContain(GetLocalizedMessage("EMAIL_ALREADY_REGISTERED", culture));
        dbContext.Users.Count().ShouldBe(1);
    }

    [Theory]
    [ClassData(typeof(CultureInlineDataTest))]
    public async Task Error_Should_Return_BadRequest_When_Request_Is_Invalid(string culture)
    {
        // Arrange
        await using var factory = CreateFactory();
        using var client = CreateApiClient(factory);
        ApplyAcceptLanguageHeader(client, culture);
        var request = RequestRegisterUserJsonFactory.Build();
        request.Email = "invalid-email";
        request.Password = "123";

        // Act
        var response = await client.PostAsJsonAsync(METHOD, request);

        // Assert
        var errors = await GetErrorsAsync(response);

        response.StatusCode.ShouldBe(System.Net.HttpStatusCode.BadRequest);
        errors.ShouldContain(GetLocalizedMessage("INVALID_EMAIL", culture));
        errors.ShouldContain(GetLocalizedMessage("INVALID_PASSWORD", culture));
    }
}
