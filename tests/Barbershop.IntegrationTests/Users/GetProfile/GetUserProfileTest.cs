using BarberShop.Domain.Entities;
using BarberShop.Infrastructure.DataAccess;
using Barbershop.IntegrationTests.Infrastructure;
using Barbershop.IntegrationTests.Infrastructure.Authentication;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Barbershop.IntegrationTests.Users.GetProfile;

public class GetUserProfileTest
{
    private const string METHOD = "/api/User";

    [Fact]
    public async Task Success_Should_Get_Logged_User_Profile()
    {
        // Arrange
        await using var factory = TestHostBuilder.CreateFactory();
        using var client = factory.CreateApiClient();

        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BarberShopDbContext>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var user = new User
        {
            Name = "Profile User",
            Email = "profile.user@test.com",
            Password = "hashed-password",
            UserIdentifier = Guid.NewGuid()
        };
        await TestDataSeeder.SeedUserAsync(dbContext, user);

        var token = new TestJwtTokenBuilder(configuration).GenerateToken(user);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await client.GetAsync(METHOD);

        // Assert
        var responseJson = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        responseJson.RootElement.GetProperty("name").GetString().ShouldBe(user.Name);
        responseJson.RootElement.GetProperty("email").GetString().ShouldBe(user.Email);
    }

    [Fact]
    public async Task Error_Should_Return_Unauthorized_When_Request_Has_No_Token()
    {
        // Arrange
        await using var factory = TestHostBuilder.CreateFactory();
        using var client = factory.CreateApiClient();

        // Act
        var response = await client.GetAsync(METHOD);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Error_Should_Return_Unauthorized_When_Token_Is_Invalid()
    {
        // Arrange
        await using var factory = TestHostBuilder.CreateFactory();
        using var client = factory.CreateApiClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "invalid-token");

        // Act
        var response = await client.GetAsync(METHOD);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
