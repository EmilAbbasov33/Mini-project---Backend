namespace ElearningMvc.Helpers.Extensions;

public static class AdminFormattingExtensions
{
    public static readonly string[] AzMonths =
    [
        "yanvar", "fevral", "mart", "aprel", "may", "iyun",
        "iyul", "avqust", "sentyabr", "oktyabr", "noyabr", "dekabr"
    ];

    public static string ToPriceText(this decimal price) =>
        price % 1m == 0 ? $"₼{price:0}" : $"₼{price:0.00}";
}
