using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Areas.Admin.ViewModels;

public sealed record PageHeaderVM(
    string Title,
    string? Breadcrumb = null,
    string? Lead = null,
    string? PrimaryUrl = null,
    string? PrimaryText = null,
    string? SecondaryUrl = null,
    string? SecondaryText = null,
    bool IsLargeTitle = false);

public sealed record SaveBarVM(
    string CancelUrl,
    string SubmitText = "Yadda saxla",
    string CancelText = "Ləğv et");

public sealed record AsideStatVM(string Label, string Value);

public sealed record AsideCardVM(
    string Image,
    string Title,
    string Summary,
    IReadOnlyList<AsideStatVM> Stats,
    string? ActionText = null,
    string? ActionUrl = null,
    bool ActionNewTab = false,
    bool IsLiveSettings = false);

public static class AdminAsideExtensions
{
    public const string ViewDataKey = "AdminAsideCard";

    public static void SetAside(this Controller controller, AsideCardVM aside) =>
        controller.ViewData[ViewDataKey] = aside;
}

public static class AdminFormatting
{
    public static readonly string[] AzMonths =
    [
        "yanvar", "fevral", "mart", "aprel", "may", "iyun",
        "iyul", "avqust", "sentyabr", "oktyabr", "noyabr", "dekabr"
    ];

    public static string FormatPrice(decimal price) =>
        price % 1m == 0 ? $"₼{price:0}" : $"₼{price:0.00}";
}

public static class AdminPresets
{
    public static readonly (string Icon, string Label)[] FeatureIcons =
    [
        ("fa-graduation-cap", "Məzun papağı"),
        ("fa-globe", "Qlobus"),
        ("fa-home", "Ev"),
        ("fa-book-open", "Kitab"),
        ("fa-award", "Sertifikat"),
        ("fa-clock", "Saat"),
        ("fa-star", "Ulduz"),
        ("fa-laptop-code", "Kod"),
        ("fa-users", "İcma"),
        ("fa-certificate", "Diplom"),
        ("fa-check-circle", "Təsdiq"),
        ("fa-lightbulb", "İdeya")
    ];
}
