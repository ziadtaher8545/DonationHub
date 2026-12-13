using Microsoft.AspNetCore.Cors.Infrastructure;
using System.ComponentModel.DataAnnotations;

namespace DonationHub.Api.Options;

public sealed class CorsOptions
{
    public const string SectionName = "Cors";
    public const string PolicyName = "Frontend";

    [Required, MinLength(1)]
    public string[] AllowedOrigins { get; set; } = [];

    [Required, MinLength(1)]
    public string[] AllowedMethods { get; set; } = ["GET", "POST", "PUT", "PATCH", "DELETE"];

    [Required, MinLength(1)]
    public string[] AllowedHeaders { get; set; } = ["Accept", "Accept-Language", "Authorization", "Content-Type", "Idempotency-Key"];

    public string[] ExposedHeaders { get; set; } = ["Retry-After"];


    public void ConfigurePolicy(CorsPolicyBuilder policy)
    {
        policy.WithOrigins(AllowedOrigins)
            .WithMethods(AllowedMethods)
            .WithHeaders(AllowedHeaders);

        if (ExposedHeaders is { Length: > 0 })
        {
            policy.WithExposedHeaders(ExposedHeaders);
        }
    }


}
