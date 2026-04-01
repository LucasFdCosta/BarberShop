using BarberShop.Domain.Entities;
using BarberShop.Infrastructure.DataAccess;
using Barbershop.IntegrationTests.Infrastructure;
using Barbershop.IntegrationTests.Infrastructure.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using System.Net;
using System.Net.Http.Headers;

namespace Barbershop.IntegrationTests.Users.Delete;

public class DeleteUserProfileTest
{
    private const string METHOD = "/api/User";

    [Fact]
    public async Task Success_Should_Delete_User_Profile()
    {
        // Arrange
        await using var factory = TestHostBuilder.CreateFactory();
        using var client = factory.CreateApiClient();

        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BarberShopDbContext>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var user = new User
        {
            Name = "Delete User",
            Email = "delete.user@test.com",
            Password = "hashed-password",
            UserIdentifier = Guid.NewGuid()
        };
        await TestDataSeeder.SeedUserAsync(dbContext, user);

        var token = new TestJwtTokenBuilder(configuration).GenerateToken(user);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await client.DeleteAsync(METHOD);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        var userExists = await dbContext.Users.AnyAsync(u => u.Id == user.Id);
        userExists.ShouldBeFalse();
    }

    [Fact]
    public async Task Error_Should_Return_Unauthorized_When_Request_Has_No_Token()
    {
        // Arrange
        await using var factory = TestHostBuilder.CreateFactory();
        using var client = factory.CreateApiClient();

        // Act
        var response = await client.DeleteAsync(METHOD);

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
        var response = await client.DeleteAsync(METHOD);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
