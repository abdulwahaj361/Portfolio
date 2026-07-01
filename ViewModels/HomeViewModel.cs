namespace Portfolio.ViewModels;

public class HomeViewModel : PageViewModelBase
{
    public string HeroTitle { get; init; } = string.Empty;
    public string HeroSubtitle { get; init; } = string.Empty;
    public string HeroDescription { get; init; } = string.Empty;
    public IReadOnlyList<string> Highlights { get; init; } = [];
}
