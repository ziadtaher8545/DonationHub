using System.Globalization;
using DonationHub.Application.Common.Caching;
using DonationHub.Application.Localization;

namespace DonationHub.Application.Tests;

public class RequestLanguageTests
{
    [Theory]
    [InlineData("ar", "اسم عربي", "اسم عربي")]
    [InlineData("en", "English name", "English name")]
    public void Public_value_selection_uses_current_UI_culture(
        string cultureName,
        string arabicValue,
        string englishValue)
    {
        var originalCulture = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(cultureName);

            Assert.Equal(cultureName, RequestLanguage.Current);
            Assert.Equal(cultureName == "ar" ? arabicValue : englishValue,
                RequestLanguage.Select(arabicValue, englishValue));
        }
        finally
        {
            CultureInfo.CurrentUICulture = originalCulture;
        }
    }

    [Fact]
    public void Category_cache_keys_are_separated_by_language()
    {
        Assert.NotEqual(CacheKeyBuilder.Categories(7, "en"), CacheKeyBuilder.Categories(7, "ar"));
        Assert.Equal("categories:v7:en", CacheKeyBuilder.Categories(7, "en"));
        Assert.Equal("categories:v7:ar", CacheKeyBuilder.Categories(7, "ar"));
    }
}
