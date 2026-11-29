namespace ElearningMvc.ViewModels.Accounts;

/// <summary>The ready-made subjects a signed-in user can pick when writing to the admins.</summary>
public static class SupportTopics
{
    /// <summary>Posted instead of a subject when the user wants to write their own title.</summary>
    public const string Other = "__other";

    public static readonly IReadOnlyList<string> Presets =
    [
        "Texniki problem",
        "Ödəniş və qaimə",
        "Kursa qeydiyyat",
        "Sertifikat",
        "Hesab və giriş",
        "Təklif və ya şikayət"
    ];
}