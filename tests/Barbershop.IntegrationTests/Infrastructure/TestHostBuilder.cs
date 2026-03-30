namespace Barbershop.IntegrationTests.Infrastructure;

public static class TestHostBuilder
{
    public static CustomWebApplicationFactory CreateFactory()
    {
        return new CustomWebApplicationFactory($"integration-tests-{Guid.NewGuid()}");
    }
}
