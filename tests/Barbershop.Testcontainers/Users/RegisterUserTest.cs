using Barbershop.Testcontainers.Infrastructure;
using CommomTestUtilities.Factories.Requests;
using Microsoft.EntityFrameworkCore;
using Shouldly;
using System.Net.Http.Json;
using System.Text.Json;

namespace Barbershop.Testcontainers.Users;

public class RegisterUserTest : BaseIntegrationTest
{
    private readonly HttpClient _client;
    
    private const string Method = "/api/User";

    public RegisterUserTest(IntegrationTestWebAppFactory factory) : base(factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Success_Should_Register_User()
    {
        // Arrange
        var request = RequestRegisterUserJsonFactory.Build();

        // Act
        var response = await _client
            .PostAsJsonAsync(Method, request);
        
        // Assert
        var body = await response.Content.ReadAsStreamAsync();
        var parsedResponse = await JsonDocument.ParseAsync(body);

        response.StatusCode
            .ShouldBe(System.Net.HttpStatusCode.Created);
        parsedResponse.RootElement
            .GetProperty("name")
            .GetString()
            .ShouldBe(request.Name);
        parsedResponse.RootElement
            .GetProperty("token")
            .GetString()
            .ShouldNotBeNullOrWhiteSpace();

        var user = await DbContext.Users
            .SingleAsync(u => u.Email == request.Email);

        user.ShouldNotBeNull();
        user.Name.ShouldBe(request.Name);
        user.Email.ShouldBe(request.Email);
        user.Password.ShouldNotBe(request.Password);
        user.UserIdentifier.ShouldNotBe(Guid.Empty);
    }
}