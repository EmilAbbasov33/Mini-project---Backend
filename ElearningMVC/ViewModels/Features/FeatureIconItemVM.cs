namespace ElearningMvc.ViewModels.Features;

/// <summary>One icon of the library with the number of cards that use it.</summary>
public sealed record FeatureIconItemVM(int Id, string Name, string ImageUrl, int UsedBy);