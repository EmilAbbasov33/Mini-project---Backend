namespace ElearningMvc.ViewModels.Shared;

/// <summary>Content of a full-page status message (403, 404, 500).</summary>
public record StatusPageVM(string Code, string Heading, string Message, string? Detail = null);
