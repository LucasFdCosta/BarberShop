using BarberShop.Exception;
using BarberShop.Domain.Entities;
using Microsoft.Net.Http.Headers;
using System.Globalization;
using System.Text.Json;

namespace Barbershop.IntegrationTests.Infrastructure;

public abstract class BarberShopClassFixture
{
    protected static CustomWebApplicationFactory CreateFactory() => TestHostBuilder.CreateFactory();

    protected static HttpClient CreateApiClient(CustomWebApplicationFactory factory) => factory.CreateApiClient();

    protected static void ApplyAcceptLanguageHeader(HttpClient client, string culture)
    {
        client.DefaultRequestHeaders.Remove(HeaderNames.AcceptLanguage);
        client.DefaultRequestHeaders.Add(HeaderNames.AcceptLanguage, culture);
    }

    protected static async Task<IReadOnlyList<string?>> GetErrorsAsync(HttpResponseMessage response)
    {
        var responseJson = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());

        return responseJson.RootElement.GetProperty("errors")
            .EnumerateArray()
            .Select(error => error.GetString())
            .ToList();
    }

    protected static string GetLocalizedMessage(string resourceKey, string culture)
    {
        var localizedMessage = ResourceErrorMessages.ResourceManager.GetString(resourceKey, new CultureInfo(culture));

        return localizedMessage ?? throw new InvalidOperationException($"Resource key '{resourceKey}' was not found for culture '{culture}'.");
    }

    protected static Billing PrepareBilling(Billing billing)
    {
        billing.User = null!;
        return billing;
    }
}
