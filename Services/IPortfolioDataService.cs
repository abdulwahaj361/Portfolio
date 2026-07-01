using Portfolio.ViewModels;

namespace Portfolio.Services;

public interface IPortfolioDataService
{
    HomeViewModel GetHomePage();
    AboutViewModel GetAboutPage();
    SkillsViewModel GetSkillsPage();
    ExperienceViewModel GetExperiencePage();
    ProjectsViewModel GetProjectsPage();
    ContactViewModel GetContactPage();
    ResumeViewModel GetResumePage();
    LayoutViewModel GetLayoutData(NavPage activePage, SeoMetaViewModel seo);
    SeoMetaViewModel CreateSeo(string title, string description, string keywords, string path);
}
