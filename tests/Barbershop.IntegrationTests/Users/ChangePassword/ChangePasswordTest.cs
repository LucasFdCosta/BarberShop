using BarberShop.Communication.Requests;
using BarberShop.Domain.Entities;
using BarberShop.Domain.Security.Cryptography;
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

namespace Barbershop.IntegrationTests.Users.ChangePassword;

public class ChangePasswordTest
{
    private const string METHOD = "/api/User/change-password";

    [Fact]
    public async Task Success_Should_Change_Password()
    {
        // Arrange
        await using var factory = TestHostBuilder.CreateFactory();
        using var client = factory.CreateApiClient();
        const string currentPassword = "!Aa11234";
        const string newPassword = "!Bb11234";

        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BarberShopDbContext>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var passwordEncrypter = scope.ServiceProvider.GetRequiredService<IPasswordEncrypter>();
        var user = new User
        {
            Name = "Password User",
            Email = "password.user@test.com",
            Password = passwordEncrypter.Encrypt(currentPassword),
            UserIdentifier = Guid.NewGuid()
        };
        await TestDataSeeder.SeedUserAsync(dbContext, user);

        var oldHashedPassword = user.Password;
        var token = new TestJwtTokenBuilder(configuration).GenerateToken(user);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var request = new RequestChangePasswordJson
        {
            Password = currentPassword,
            NewPassword = newPassword
        };

        // Act
        var response = await client.PutAsJsonAsync(METHOD, request);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        await using var assertScope = factory.Services.CreateAsyncScope();
        var assertDbContext = assertScope.ServiceProvider.GetRequiredService<BarberShopDbContext>();
        var updatedUser = await assertDbContext.Users.AsNoTracking().SingleAsync(u => u.Id == user.Id);
        updatedUser.Password.ShouldNotBe(oldHashedPassword);
        passwordEncrypter.Verify(currentPassword, updatedUser.Password).ShouldBeFalse();
        passwordEncrypter.Verify(newPassword, updatedUser.Password).ShouldBeTrue();
    }

    [Fact]
    public async Task Error_Should_Return_Unauthorized_When_Request_Has_No_Token()
    {
        // Arrange
        await using var factory = TestHostBuilder.CreateFactory();
        using var client = factory.CreateApiClient();
        var request = new RequestChangePasswordJson
        {
            Password = "!Aa11234",
            NewPassword = "!Bb11234"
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

        var request = new RequestChangePasswordJson
        {
            Password = "!Aa11234",
            NewPassword = "!Bb11234"
        };

        // Act
        var response = await client.PutAsJsonAsync(METHOD, request);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Error_Should_Return_BadRequest_When_Current_Password_Is_Wrong()
    {
        // Arrange
        await using var factory = TestHostBuilder.CreateFactory();
        using var client = factory.CreateApiClient();
        const string currentPassword = "!Aa11234";

        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BarberShopDbContext>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var passwordEncrypter = scope.ServiceProvider.GetRequiredService<IPasswordEncrypter>();
        var user = new User
        {
            Name = "Password User",
            Email = "password.user@test.com",
            Password = passwordEncrypter.Encrypt(currentPassword),
            UserIdentifier = Guid.NewGuid()
        };
        await TestDataSeeder.SeedUserAsync(dbContext, user);

        var token = new TestJwtTokenBuilder(configuration).GenerateToken(user);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var request = new RequestChangePasswordJson
        {
            Password = "!Cc11234",
            NewPassword = "!Bb11234"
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
        errors.ShouldContain("The password is incorrect.");
    }

    [Fact]
    public async Task Error_Should_Return_BadRequest_When_New_Password_Is_Invalid()
    {
        // Arrange
        await using var factory = TestHostBuilder.CreateFactory();
        using var client = factory.CreateApiClient();
        const string currentPassword = "!Aa11234";

        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BarberShopDbContext>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var passwordEncrypter = scope.ServiceProvider.GetRequiredService<IPasswordEncrypter>();
        var user = new User
        {
            Name = "Password User",
            Email = "password.user@test.com",
            Password = passwordEncrypter.Encrypt(currentPassword),
            UserIdentifier = Guid.NewGuid()
        };
        await TestDataSeeder.SeedUserAsync(dbContext, user);

        var token = new TestJwtTokenBuilder(configuration).GenerateToken(user);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var request = new RequestChangePasswordJson
        {
            Password = currentPassword,
            NewPassword = "123"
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
        errors.ShouldContain("Your password must have at least 8 characters, at least one capital letter, one lowercase letter, a number and an special character (!, _, @, -, .).");
    }
}
