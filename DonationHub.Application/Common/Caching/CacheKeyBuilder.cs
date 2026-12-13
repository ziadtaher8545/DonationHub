using System.Text;

namespace DonationHub.Application.Common.Caching;

public static class CacheKeyBuilder
{
    public static string Categories(long version, string language)
    {
        return $"categories:v{version}:{NormalizeLanguage(language)}";
    }

    public static string CategoryDetails(long version, Guid categoryId, string language)
        => $"categories:details:v{version}:{categoryId:N}:{NormalizeLanguage(language)}";

    public static string CampaignsList(long version, string language, int page, int pageSize, Guid? categoryId, string? status, string? search, string? sortBy, bool descending)
    {
        StringBuilder key = new StringBuilder();
        key.Append($"campaigns:list:v{version}:");
        key.Append($"{NormalizeLanguage(language)}:");
        key.Append($"page={page}:");
        key.Append($"size={pageSize}:");
        key.Append($"category={categoryId?.ToString("N") ?? "all"}:");
        key.Append($"status={NormalizeSegment(status)}:");
        key.Append($"search={search}:");
        key.Append($"sort={NormalizeSegment(sortBy)}:");
        key.Append($"desc={descending}");
        return key.ToString();
    }

    public static string CampaignDetails(long version, Guid campaignId, string language)
    {
        return
            $"campaigns:details:v{version}:{campaignId:N}:" +
            NormalizeLanguage(language);
    }

    public static string DonationsList(long version, int page, int pageSize, Guid? campaignId, Guid? donorId, string? status, string? sortBy, bool descending, DateTimeOffset? from, DateTimeOffset? to)
    {
        StringBuilder key = new StringBuilder();
        key.Append($"donations:list:v{version}:");
        key.Append($"page={page}:");
        key.Append($"size={pageSize}:");
        key.Append($"campaign={campaignId?.ToString("N") ?? "all"}:");
        key.Append($"donor={donorId?.ToString("N") ?? "all"}:");
        key.Append($"status={NormalizeSegment(status)}:");
        key.Append($"sort={NormalizeSegment(sortBy)}:");
        key.Append($"desc={descending}");
        key.Append($"from={from?.ToString("yyyy-MM-ddTHH:mm:ssZ") ?? "all"}:");
        key.Append($"to={to?.ToString("yyyy-MM-ddTHH:mm:ssZ") ?? "all"}");
        return key.ToString();
    }



    private static string NormalizeLanguage(string language)
    {
        return string.IsNullOrWhiteSpace(language)
            ? "en"
            : language.Trim().ToLowerInvariant();
    }

    private static string NormalizeSegment(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? "all"
            : value.Trim().ToLowerInvariant();
    }

}
