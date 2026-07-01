namespace Portfolio.ViewModels;

public class ContactViewModel : PageViewModelBase
{
    public string PageDescription { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public string Location { get; init; } = string.Empty;
    public string GitHubUrl { get; init; } = string.Empty;
    public string LinkedInUrl { get; init; } = string.Empty;
    public IReadOnlyList<ContactMethodViewModel> Methods { get; init; } = [];
}

public class ContactMethodViewModel
{
    public string Label { get; init; } = string.Empty;
    public string Value { get; init; } = string.Empty;
    public string Icon { get; init; } = "bi-envelope";
    public string? Url { get; init; }
}
