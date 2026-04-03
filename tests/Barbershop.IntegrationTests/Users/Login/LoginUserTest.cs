using BarberShop.Communication.Requests;
using BarberShop.Domain.Entities;
using BarberShop.Domain.Security.Cryptography;
using BarberShop.Infrastructure.DataAccess;
using Barbershop.IntegrationTests.InlineData;
using Barbershop.IntegrationTests.Infrastructure;
using CommomTestUtilities.Factories.Requests;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Barbershop.IntegrationTests.Users.Login;

public class LoginUserTest : BarberShopClassFixture
{
    private const string METHOD = "/api/User/Login";

    [Fact]
    public async Task Success_Should_Login_User()
    {
        // Arrange
        await using var factory = CreateFactory();
        using var client = CreateApiClient(factory);
        const string password = "!Aa11234";

        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BarberShopDbContext>();
        var passwordEncrypter = scope.ServiceProvider.GetRequiredService<IPasswordEncrypter>();
        var user = new User
        {
            Name = "Login User",
            Email = "login.user@test.com",
            Password = passwordEncrypter.Encrypt(password),
            UserIdentifier = Guid.NewGuid()
        };
        await TestDataSeeder.SeedUserAsync(dbContext, user);

        var request = new RequestLoginJson
        {
            Email = user.Email,
            Password = password
        };

        // Act
        var response = await client.PostAsJsonAsync(METHOD, request);

        // Assert
        var responseJson = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        var userCount = await dbContext.Users.CountAsync();

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        responseJson.RootElement.GetProperty("name").GetString().ShouldBe(user.Name);
        responseJson.RootElement.GetProperty("token").GetString().ShouldNotBeNullOrWhiteSpace();
        userCount.ShouldBe(1);
    }

    [Theory]
    [ClassData(typeof(CultureInlineDataTest))]
    public async Task Error_Should_Return_Unauthorized_When_Credentials_Are_Invalid(string culture)
    {
        // Arrange
        await using var factory = CreateFactory();
        using var client = CreateApiClient(factory);
        ApplyAcceptLanguageHeader(client, culture);
        const string password = "!Aa11234";

        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BarberShopDbContext>();
        var passwordEncrypter = scope.ServiceProvider.GetRequiredService<IPasswordEncrypter>();
        var user = new User
        {
            Name = "Login User",
            Email = "login.user@test.com",
            Password = passwordEncrypter.Encrypt(password),
            UserIdentifier = Guid.NewGuid()
        };
        await TestDataSeeder.SeedUserAsync(dbContext, user);

        var request = RequestLoginJsonFactory.Build();
        request.Email = user.Email;
        request.Password = "wrong-password";

        // Act
        var response = await client.PostAsJsonAsync(METHOD, request);

        // Assert
        var errors = await GetErrorsAsync(response);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        errors.ShouldContain(GetLocalizedMessage("INVALID_LOGIN_CREDENTIALS", culture));
    }
}
