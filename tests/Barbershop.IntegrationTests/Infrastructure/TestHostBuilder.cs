namespace Barbershop.IntegrationTests.Infrastructure;

public static class TestHostBuilder
{
    public static CustomWebApplicationFactory CreateFactory(Dictionary<string, string?>? configurationOverrides = null)
    {
        return new CustomWebApplicationFactory($"integration-tests-{Guid.NewGuid()}", configurationOverrides);
    }
}
