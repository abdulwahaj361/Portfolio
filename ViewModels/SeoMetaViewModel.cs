namespace Portfolio.ViewModels;

public class SeoMetaViewModel
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Keywords { get; set; } = string.Empty;
    public string CanonicalUrl { get; set; } = string.Empty;
    public string OgImage { get; set; } = "/images/og-image.svg";
}
