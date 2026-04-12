using BarberShop.Infrastructure.Security.Tokens;
using Microsoft.Extensions.Options;
using Shouldly;

namespace Barbershop.IntegrationTests.Infrastructure.Authentication;

public class JwtOptionsValidationTest
{
    [Fact]
    public void Error_Should_Fail_Startup_When_Signing_Key_Is_Missing()
    {
        var configurationOverrides = new Dictionary<string, string?>
        {
            [$"{JwtOptions.SectionName}:SigningKey"] = null
        };

        using var factory = TestHostBuilder.CreateFactory(configurationOverrides);

        var exception = Should.Throw<OptionsValidationException>(() => factory.CreateApiClient());

        exception.OptionsName.ShouldBe(Options.DefaultName);
        exception.OptionsType.ShouldBe(typeof(JwtOptions));
        exception.Message.ShouldContain(nameof(JwtOptions.SigningKey));
    }

    [Fact]
    public void Error_Should_Fail_Startup_When_Token_Validity_Is_Zero()
    {
        var configurationOverrides = new Dictionary<string, string?>
        {
            [$"{JwtOptions.SectionName}:TokenValidityInMinutes"] = "0"
        };

        using var factory = TestHostBuilder.CreateFactory(configurationOverrides);

        var exception = Should.Throw<OptionsValidationException>(() => factory.CreateApiClient());

        exception.OptionsName.ShouldBe(Options.DefaultName);
        exception.OptionsType.ShouldBe(typeof(JwtOptions));
        exception.Message.ShouldContain(nameof(JwtOptions.TokenValidityInMinutes));
    }
}
