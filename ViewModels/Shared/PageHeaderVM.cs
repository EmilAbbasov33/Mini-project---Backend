namespace ElearningMvc.ViewModels.Shared;

public sealed record PageHeaderVM(
    string Title,
    string? Breadcrumb = null,
    string? Lead = null,
    string? PrimaryUrl = null,
    string? PrimaryText = null,
    string? SecondaryUrl = null,
    string? SecondaryText = null,
    bool IsLargeTitle = false,
    bool PrimaryOpensModal = false);
