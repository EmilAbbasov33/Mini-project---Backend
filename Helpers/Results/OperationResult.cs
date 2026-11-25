namespace ElearningMvc.Helpers.Results;

/// <summary>
/// Outcome of a service operation that can fail for a business reason.
/// <see cref="Error"/> is a user-facing message when <see cref="Succeeded"/> is false.
/// </summary>
public sealed record OperationResult(bool Succeeded, string? Error = null)
{
    /// <summary>True when the operation failed because the target entity does not exist.</summary>
    public bool IsNotFound { get; private init; }

    /// <summary>Non-null error message when <see cref="Succeeded"/> is false.</summary>
    public string ErrorMessage => Error ?? string.Empty;

    public static OperationResult Success() => new(true);
    public static OperationResult Failure(string error) => new(false, error);
    public static OperationResult NotFound(string error = "Məlumat tapılmadı.") => new(false, error) { IsNotFound = true };
}
