namespace ElearningMvc.ViewModels.Shared;

/// <summary>Input for the _RatingStars partial: <paramref name="Tag"/> is the element used per star ("small" or "i").</summary>
public sealed record RatingStarsVM(double Rating, string Tag, string ExtraCss = "");
