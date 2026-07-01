namespace Portfolio.ViewModels;

public class AboutViewModel : PageViewModelBase
{
    public string ProfileImageUrl { get; init; } = "/images/profile-placeholder.svg";
    public string Introduction { get; init; } = string.Empty;
    public IReadOnlyList<string> Interests { get; init; } = [];
    public IReadOnlyList<AboutFactViewModel> Facts { get; init; } = [];
}

public class AboutFactViewModel
{
    public string Label { get; init; } = string.Empty;
    public string Value { get; init; } = string.Empty;
    public string Icon { get; init; } = "bi-info-circle";
}
