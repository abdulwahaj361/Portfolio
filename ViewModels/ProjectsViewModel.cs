namespace Portfolio.ViewModels;

public class ProjectsViewModel : PageViewModelBase
{
    public string PageDescription { get; init; } = string.Empty;
    public IReadOnlyList<ProjectItemViewModel> Projects { get; init; } = [];
}

public class ProjectItemViewModel
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string ImageUrl { get; init; } = "/images/project-placeholder.svg";
    public IReadOnlyList<string> Technologies { get; init; } = [];
    public string? LiveUrl { get; init; }
    public string? SourceUrl { get; init; }
}
