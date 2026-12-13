using System.Globalization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging.Abstractions;

namespace DonationHub.Api.Tests;

public class RequestLocalizationTests
{
    [Theory]
    [InlineData("ar", "ar")]
    [InlineData("en", "en")]
    [InlineData("fr", "en")]
    [InlineData(null, "en")]
    public async Task AcceptLanguage_resolves_supported_culture_and_defaults_to_english(
        string? acceptLanguage,
        string expectedCulture)
    {
        var options = new RequestLocalizationOptions
        {
            DefaultRequestCulture = new RequestCulture("en"),
            SupportedCultures = [new CultureInfo("en"), new CultureInfo("ar")],
            SupportedUICultures = [new CultureInfo("en"), new CultureInfo("ar")],
            RequestCultureProviders = [new AcceptLanguageHeaderRequestCultureProvider()]
        };
        string? currentCulture = null;
        string? currentUICulture = null;
        var middleware = new RequestLocalizationMiddleware(
            _ =>
            {
                currentCulture = CultureInfo.CurrentCulture.Name;
                currentUICulture = CultureInfo.CurrentUICulture.Name;
                return Task.CompletedTask;
            },
            Microsoft.Extensions.Options.Options.Create(options),
            NullLoggerFactory.Instance);
        var context = new DefaultHttpContext();
        if (acceptLanguage is not null)
            context.Request.Headers.AcceptLanguage = acceptLanguage;

        await middleware.Invoke(context);

        Assert.Equal(expectedCulture, currentCulture);
        Assert.Equal(expectedCulture, currentUICulture);
    }
}

