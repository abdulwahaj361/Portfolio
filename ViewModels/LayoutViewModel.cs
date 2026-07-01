namespace Portfolio.ViewModels;

public class LayoutViewModel
{
    public NavPage ActivePage { get; init; }
    public SeoMetaViewModel Seo { get; init; } = new();
    public string SiteName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string GitHubUrl { get; init; } = string.Empty;
    public string LinkedInUrl { get; init; } = string.Empty;
    public int CopyrightYear { get; init; } = DateTime.UtcNow.Year;
}
