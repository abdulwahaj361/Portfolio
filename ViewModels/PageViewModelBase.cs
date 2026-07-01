namespace Portfolio.ViewModels;

public abstract class PageViewModelBase
{
    public NavPage ActivePage { get; init; }
    public SeoMetaViewModel Seo { get; init; } = new();
}
