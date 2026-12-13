using System.Globalization;

namespace DonationHub.Application.Localization;

public static class RequestLanguage
{
    public const string English = "en";
    public const string Arabic = "ar";

    public static string Current => IsArabic ? Arabic : English;

    public static T Select<T>(T arabicValue, T englishValue) =>
        IsArabic ? arabicValue : englishValue;

    public static bool IsArabic => string.Equals(
        CultureInfo.CurrentUICulture.TwoLetterISOLanguageName,
        Arabic,
        StringComparison.OrdinalIgnoreCase);
}
