namespace Portfolio.ViewModels;

public class SkillsViewModel : PageViewModelBase
{
    public string PageDescription { get; init; } = string.Empty;
    public IReadOnlyList<SkillCategoryViewModel> Categories { get; init; } = [];
}

public class SkillCategoryViewModel
{
    public string Name { get; init; } = string.Empty;
    public string Icon { get; init; } = "bi-code-slash";
    public IReadOnlyList<SkillItemViewModel> Skills { get; init; } = [];
}

public class SkillItemViewModel
{
    public string Name { get; init; } = string.Empty;
    public int Proficiency { get; init; }
}
