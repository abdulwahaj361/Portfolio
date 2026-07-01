namespace Portfolio.Models;

public class SiteSettings
{
    public const string SectionName = "SiteSettings";

    public string SiteName { get; set; } = "Your Name";
    public string Tagline { get; set; } = "Senior ASP.NET Core Developer";
    public string Email { get; set; } = "hello@example.com";
    public string GitHubUrl { get; set; } = "https://github.com/yourusername";
    public string LinkedInUrl { get; set; } = "https://linkedin.com/in/yourusername";
    public string BaseUrl { get; set; } = "https://yourdomain.com";
    public string Location { get; set; } = "Your City, Country";
    public string Phone { get; set; } = "+1 (555) 000-0000";
}
