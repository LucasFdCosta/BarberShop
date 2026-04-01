using BarberShop.Infrastructure.DataAccess;
using Barbershop.IntegrationTests.Infrastructure;
using CommomTestUtilities.Factories.Requests;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using System.Text.Json;
using System.Net.Http.Json;

namespace Barbershop.IntegrationTests.Users.Register;

public class RegisterUserTest
{
    private const string METHOD = "/api/User";

    [Fact]
    public async Task Success_Should_Register_User()
    {
        // Arrange
        await using var factory = TestHostBuilder.CreateFactory();
        using var client = factory.CreateApiClient();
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

    [Fact]
    public async Task Error_Should_Return_BadRequest_When_Email_Is_Already_Registered()
    {
        // Arrange
        await using var factory = TestHostBuilder.CreateFactory();
        using var client = factory.CreateApiClient();
        var request = RequestRegisterUserJsonFactory.Build();

        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BarberShopDbContext>();
        await client.PostAsJsonAsync(METHOD, request);

        // Act
        var response = await client.PostAsJsonAsync(METHOD, request);

        // Assert
        var responseJson = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        var errors = responseJson.RootElement.GetProperty("errors")
            .EnumerateArray()
            .Select(error => error.GetString())
            .ToList();

        response.StatusCode.ShouldBe(System.Net.HttpStatusCode.BadRequest);
        errors.ShouldContain("The provided email is already in use");
        dbContext.Users.Count().ShouldBe(1);
    }

    [Fact]
    public async Task Error_Should_Return_BadRequest_When_Request_Is_Invalid()
    {
        // Arrange
        await using var factory = TestHostBuilder.CreateFactory();
        using var client = factory.CreateApiClient();
        var request = RequestRegisterUserJsonFactory.Build();
        request.Email = "invalid-email";
        request.Password = "123";

        // Act
        var response = await client.PostAsJsonAsync(METHOD, request);

        // Assert
        var responseJson = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        var errors = responseJson.RootElement.GetProperty("errors")
            .EnumerateArray()
            .Select(error => error.GetString())
            .ToList();

        response.StatusCode.ShouldBe(System.Net.HttpStatusCode.BadRequest);
        errors.ShouldContain("The provided email is not a valid email address.");
        errors.ShouldContain("Your password must have at least 8 characters, at least one capital letter, one lowercase letter, a number and an special character (!, _, @, -, .).");
    }
}
