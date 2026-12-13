using System.ComponentModel.DataAnnotations;

namespace DonationHub.Api.Options;



public sealed class RateLimitOptions
{

    [Range(1, int.MaxValue)]
    public int GlobalPermitLimit { get; set; } = 100;

    [Range(1, int.MaxValue)]
    public int AuthPermitLimit { get; set; } = 10;

    [Range(1, int.MaxValue)]
    public int DonationsPermitLimit { get; set; } = 20;

    [Range(1, 86400)]
    public int WindowSeconds { get; set; } = 60;
    [Range(1, 60)]
    public int AuthSegmentsPerWindow { get; set; } = 6;
}

