namespace ElearningMvc.ViewModels.Features;

/// <summary>
/// Everything the Features page changes in one go: the cards in their new order
/// (new cards have Id 0) and the cards to remove.
/// </summary>
public class FeatureBoardVM
{
    public const int MaxCards = 12;

    public List<FeatureCardVM> Cards { get; set; } = [];

    public List<int> DeletedIds { get; set; } = [];
}