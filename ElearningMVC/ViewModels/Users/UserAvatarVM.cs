namespace ElearningMvc.ViewModels.Users;

/// <summary>A round user picture for the admin panel; falls back to the initials when there is no picture.</summary>
public sealed record UserAvatarVM(string? Name, string? ImageUrl, int Size = 36, string Background = "var(--line)")
{
    public string Initials
    {
        get
        {
            var safe = string.IsNullOrWhiteSpace(Name) ? "İS" : Name.Trim();
            var parts = safe.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return parts.Length >= 2
                ? $"{char.ToUpperInvariant(parts[0][0])}{char.ToUpperInvariant(parts[1][0])}"
                : (safe.Length >= 2 ? safe[..2].ToUpperInvariant() : safe.ToUpperInvariant());
        }
    }
}