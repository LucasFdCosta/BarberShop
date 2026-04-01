using BarberShop.Communication.Requests;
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
using System.Net.Http.Json;
using System.Text.Json;

namespace Barbershop.IntegrationTests.Users.Update;

public class UpdateUserProfileTest
{
    private const string METHOD = "/api/User";

    [Fact]
    public async Task Success_Should_Update_User_Profile()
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

        var request = new RequestUpdateUserJson
        {
            Name = "Updated User",
            Email = "updated.user@test.com"
        };

        // Act
        var response = await client.PutAsJsonAsync(METHOD, request);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        await using var assertScope = factory.Services.CreateAsyncScope();
        var assertDbContext = assertScope.ServiceProvider.GetRequiredService<BarberShopDbContext>();
        var updatedUser = await assertDbContext.Users.AsNoTracking().SingleAsync(u => u.Id == user.Id);
        updatedUser.Name.ShouldBe(request.Name);
        updatedUser.Email.ShouldBe(request.Email);
    }

    [Fact]
    public async Task Error_Should_Return_Unauthorized_When_Request_Has_No_Token()
    {
        // Arrange
        await using var factory = TestHostBuilder.CreateFactory();
        using var client = factory.CreateApiClient();
        var request = new RequestUpdateUserJson
        {
            Name = "Updated User",
            Email = "updated.user@test.com"
        };

        // Act
        var response = await client.PutAsJsonAsync(METHOD, request);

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

        var request = new RequestUpdateUserJson
        {
            Name = "Updated User",
            Email = "updated.user@test.com"
        };

        // Act
        var response = await client.PutAsJsonAsync(METHOD, request);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Error_Should_Return_BadRequest_When_Email_Is_Already_Registered()
    {
        // Arrange
        await using var factory = TestHostBuilder.CreateFactory();
        using var client = factory.CreateApiClient();

        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BarberShopDbContext>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

        var loggedUser = new User
        {
            Name = "Profile User",
            Email = "profile.user@test.com",
            Password = "hashed-password",
            UserIdentifier = Guid.NewGuid()
        };
        var existingUser = new User
        {
            Name = "Existing User",
            Email = "existing.user@test.com",
            Password = "hashed-password",
            UserIdentifier = Guid.NewGuid()
        };

        await TestDataSeeder.SeedUserAsync(dbContext, loggedUser);
        await TestDataSeeder.SeedUserAsync(dbContext, existingUser);

        var token = new TestJwtTokenBuilder(configuration).GenerateToken(loggedUser);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var request = new RequestUpdateUserJson
        {
            Name = "Updated User",
            Email = existingUser.Email
        };

        // Act
        var response = await client.PutAsJsonAsync(METHOD, request);

        // Assert
        var responseJson = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        var errors = responseJson.RootElement.GetProperty("errors")
            .EnumerateArray()
            .Select(error => error.GetString())
            .ToList();

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        errors.ShouldContain("The provided email is already in use");
    }

    [Fact]
    public async Task Error_Should_Return_BadRequest_When_Request_Is_Invalid()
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

        var request = new RequestUpdateUserJson
        {
            Name = string.Empty,
            Email = user.Email
        };

        // Act
        var response = await client.PutAsJsonAsync(METHOD, request);

        // Assert
        var responseJson = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        var errors = responseJson.RootElement.GetProperty("errors")
            .EnumerateArray()
            .Select(error => error.GetString())
            .ToList();

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        errors.ShouldContain("'Name' is required.");
    }
}
