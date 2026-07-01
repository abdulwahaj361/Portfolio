namespace Portfolio.ViewModels;

public class ResumeViewModel : PageViewModelBase
{
    public string PageDescription { get; init; } = string.Empty;
    public string ResumePdfUrl { get; init; } = "/documents/resume.pdf";
    public IReadOnlyList<ResumeSectionViewModel> Sections { get; init; } = [];
}

public class ResumeSectionViewModel
{
    public string Title { get; init; } = string.Empty;
    public IReadOnlyList<ResumeEntryViewModel> Entries { get; init; } = [];
}

public class ResumeEntryViewModel
{
    public string Heading { get; init; } = string.Empty;
    public string Subheading { get; init; } = string.Empty;
    public string Period { get; init; } = string.Empty;
    public IReadOnlyList<string> Details { get; init; } = [];
}
