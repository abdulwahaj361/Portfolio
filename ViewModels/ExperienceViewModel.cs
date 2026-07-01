namespace Portfolio.ViewModels;

public class ExperienceViewModel : PageViewModelBase
{
    public string PageDescription { get; init; } = string.Empty;
    public IReadOnlyList<ExperienceItemViewModel> Items { get; init; } = [];
}

public class ExperienceItemViewModel
{
    public string Title { get; init; } = string.Empty;
    public string Company { get; init; } = string.Empty;
    public string Location { get; init; } = string.Empty;
    public string Period { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public IReadOnlyList<string> Achievements { get; init; } = [];
    public IReadOnlyList<string> Technologies { get; init; } = [];
}
