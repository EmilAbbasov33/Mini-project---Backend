namespace ElearningMvc.ViewModels.Shared;

public sealed record AsideCardVM(
    string Image,
    string Title,
    string Summary,
    IReadOnlyList<AsideStatVM> Stats,
    string? ActionText = null,
    string? ActionUrl = null,
    bool ActionNewTab = false,
    bool IsLiveSettings = false,
    string? SceneName = null,
    VitrinSceneDataVM? SceneData = null);
