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
}
