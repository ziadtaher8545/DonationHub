using Asp.Versioning;
using DonationHub.Api.Exceptions;
using DonationHub.Api.Extension;
using DonationHub.Api.Options;
using DonationHub.Application.DependencyInjection;
using DonationHub.Application;
using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.ValueObjects;
using DonationHub.Infrastructure.Data;
using DonationHub.Infrastructure.DependencyInjection;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Localization;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.RateLimiting;

namespace DonationHub.Api;

public static class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        // Add services to the container.

        builder.Services.AddControllers();
        builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
        builder.Services.Configure<RequestLocalizationOptions>(options =>
        {
            var supportedCultures = new[] { new CultureInfo("en"), new CultureInfo("ar") };

            options.DefaultRequestCulture = new RequestCulture("en");
            options.SupportedCultures = supportedCultures;
            options.SupportedUICultures = supportedCultures;
            options.RequestCultureProviders =
            [
                new AcceptLanguageHeaderRequestCultureProvider()
            ];
        });
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        //builder.Services.AddOpenApi();

        // make Scallar to can add Authentication for this
        builder.Services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, context, cancellationToken) =>
            {
                document.Components ??= new OpenApiComponents();
                document.Security =
                            [
                                new OpenApiSecurityRequirement
                                {
                                    [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                                }
                            ];
                document.Components.SecuritySchemes =
                    new Dictionary<string, IOpenApiSecurityScheme>
                    {
                        ["Bearer"] = new OpenApiSecurityScheme
                        {
                            Type = SecuritySchemeType.Http,
                            Scheme = "bearer",
                            BearerFormat = "JWT",
                            Description = "Enter your JWT access token"
                        }
                    };

                return Task.CompletedTask;
            });
        });
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddApplicationServices();
        builder.Services.AddInfrastructureServices(builder.Configuration);

        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
        builder.Services.AddProblemDetails();


        // Versioning


        builder.Services.AddApiVersioning(options =>
        {
            // Treat 1.0 as the version when a client does not ask for one.
            options.DefaultApiVersion = new ApiVersion(1, 0);

            // Advertise supported + deprecated versions in response headers.
            options.ReportApiVersions = true;

            // Read the version from the URL segment only.
            options.ApiVersionReader = new UrlSegmentApiVersionReader();
        })
            .AddMvc()
            .AddApiExplorer(options =>
            {
                // Formats groups as "v1", "v2" - matches the /openapi/v1.json convention.
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            })
            .AddOpenApi();
        builder.Services.AddOptions<RateLimitOptions>().BindConfiguration("RateLimit").ValidateDataAnnotations().ValidateOnStart();


        var corsOptions = builder.Configuration.GetSection(CorsOptions.SectionName).Get<CorsOptions>() ?? new CorsOptions();

        builder.Services.AddOptions<CorsOptions>()
            .BindConfiguration(CorsOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        builder.Services.AddCors(options => options.AddPolicy(CorsOptions.PolicyName, corsOptions.ConfigurePolicy));

        builder.Services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = async (rejectedContext, cancellationToken) =>
            {
                var httpContext = rejectedContext.HttpContext;

                var rateLimitedError = CommonErrors.RateLimited;

                var localizer = httpContext.RequestServices.GetRequiredService<IStringLocalizer<SharedResource>>();

                var localizedMessage = localizer[rateLimitedError.Code];
                var windowSeconds = httpContext.RequestServices
                    .GetRequiredService<IOptions<RateLimitOptions>>()
                    .Value.WindowSeconds;
                var retryAfterSeconds = rejectedContext.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter) ? Math.Max(1, (int)Math.Ceiling(retryAfter.TotalSeconds))
                        : windowSeconds;

                httpContext.Response.Headers["Retry-After"] = retryAfterSeconds
                    .ToString(CultureInfo.InvariantCulture);

                await Results.Problem(statusCode: StatusCodes.Status429TooManyRequests,
                    title: localizedMessage.ResourceNotFound
                        ? rateLimitedError.Message
                        : localizedMessage.Value,
                    type: $"https://httpstatuses.io/{StatusCodes.Status429TooManyRequests}",
                    extensions: new Dictionary<string, object?>
                    {
                        ["code"] = rateLimitedError.Code
                    })
                    .ExecuteAsync(httpContext);
            };




            options.AddPolicy("global", httpContext =>
            {
                var settings = httpContext.RequestServices
                    .GetRequiredService<IOptions<RateLimitOptions>>()
                    .Value;

                var ipAddress = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

                return RateLimitPartition.GetFixedWindowLimiter(partitionKey: $"ip:{ipAddress}",

                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = settings.GlobalPermitLimit,

                        Window = TimeSpan.FromSeconds(settings.WindowSeconds),
                        QueueLimit = 0,

                        AutoReplenishment = true
                    });
            });



            options.AddPolicy("auth", httpContext =>
            {
                var settings = httpContext.RequestServices.GetRequiredService<IOptions<RateLimitOptions>>().Value;

                var ipAddress = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

                return RateLimitPartition.GetSlidingWindowLimiter(partitionKey: $"ip:{ipAddress}",
                    factory: _ => new SlidingWindowRateLimiterOptions
                    {
                        PermitLimit = settings.AuthPermitLimit,

                        Window = TimeSpan.FromSeconds(settings.WindowSeconds),

                        SegmentsPerWindow = settings.AuthSegmentsPerWindow,

                        QueueLimit = 0,

                        AutoReplenishment = true
                    });
            });


            options.AddPolicy("donations", httpContext =>
            {
                var settings = httpContext.RequestServices
                    .GetRequiredService<IOptions<RateLimitOptions>>()
                    .Value;

                var userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
                var partitionKey = !string.IsNullOrWhiteSpace(userId)
                    ? $"user:{userId}"
                    : $"ip:{httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown"}";

                return RateLimitPartition.GetSlidingWindowLimiter(
                    partitionKey: partitionKey,

                    factory: _ => new SlidingWindowRateLimiterOptions
                    {
                        PermitLimit = settings.DonationsPermitLimit,

                        Window = TimeSpan.FromSeconds(settings.WindowSeconds),

                        SegmentsPerWindow = settings.AuthSegmentsPerWindow,

                        QueueLimit = 0,

                        AutoReplenishment = true
                    });
            });
        });

        var app = builder.Build();


        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            await app.IntializeDatabaseAsync();
            app.MapOpenApi().WithDocumentPerVersion();
            app.MapScalarApiReference();
        }

        app.UseRequestLocalization();
        app.UseExceptionHandler();
        app.UseHttpsRedirection();
        app.UseRouting();
        app.UseCors(CorsOptions.PolicyName);
        app.UseAuthentication();
        app.UseRateLimiter();



        app.UseAuthorization();


        app.MapControllers();

        app.Run();





    }
}
