using DonationHub.Api.Options;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using System.ComponentModel.DataAnnotations;

namespace DonationHub.Api.Tests;

public class CorsOptionsTests
{
    [Fact]
    public void Validation_requires_exact_origins_and_rejects_wildcard_origins()
    {
        var options = new DonationHub.Api.Options.CorsOptions { AllowedOrigins = ["*"] };

        var results = new List<ValidationResult>();
        Validator.TryValidateObject(options, new ValidationContext(options), results, validateAllProperties: true);

        Assert.NotEmpty(results);
    }

    [Theory]
    [InlineData("https://frontend.example", true)]
    [InlineData("https://other.example", false)]
    public void Policy_returns_cors_headers_only_for_configured_origins(string origin, bool allowed)
    {
        var options = new DonationHub.Api.Options.CorsOptions { AllowedOrigins = ["https://frontend.example"] };
        var builder = new CorsPolicyBuilder();
        options.ConfigurePolicy(builder);
        var policy = builder.Build();
        var context = new DefaultHttpContext();
        context.Request.Headers.Origin = origin;
        var service = new CorsService(
            Microsoft.Extensions.Options.Options.Create(new Microsoft.AspNetCore.Cors.Infrastructure.CorsOptions()),
            NullLoggerFactory.Instance);

        var result = service.EvaluatePolicy(context, policy);
        service.ApplyResult(result, context.Response);

        Assert.Equal(allowed, context.Response.Headers.ContainsKey("Access-Control-Allow-Origin"));
        if (allowed)
        {
            Assert.Equal("https://frontend.example", context.Response.Headers["Access-Control-Allow-Origin"]);
            Assert.Contains("Retry-After", context.Response.Headers["Access-Control-Expose-Headers"].ToString());
        }
    }
}
