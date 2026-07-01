using Microsoft.Extensions.Options;
using Portfolio.Models;
using Portfolio.ViewModels;

namespace Portfolio.Services;

public class PortfolioDataService : IPortfolioDataService
{
    private readonly SiteSettings _settings;

    public PortfolioDataService(IOptions<SiteSettings> settings)
    {
        _settings = settings.Value;
    }

    public SeoMetaViewModel CreateSeo(string title, string description, string keywords, string path) =>
        new()
        {
            Title = title,
            Description = description,
            Keywords = keywords,
            CanonicalUrl = $"{_settings.BaseUrl.TrimEnd('/')}{path}",
            OgImage = $"{_settings.BaseUrl.TrimEnd('/')}/images/og-image.svg"
        };

    public LayoutViewModel GetLayoutData(NavPage activePage, SeoMetaViewModel seo) =>
        new()
        {
            ActivePage = activePage,
            Seo = seo,
            SiteName = _settings.SiteName,
            Email = _settings.Email,
            GitHubUrl = _settings.GitHubUrl,
            LinkedInUrl = _settings.LinkedInUrl,
            CopyrightYear = DateTime.UtcNow.Year
        };

    public HomeViewModel GetHomePage()
    {
        var seo = CreateSeo(
            $"{_settings.SiteName} | {_settings.Tagline}",
            $"Portfolio of {_settings.SiteName} — {_settings.Tagline}. Explore projects, skills, and experience.",
            "portfolio, developer, asp.net core, software engineer",
            "/");

        return new HomeViewModel
        {
            ActivePage = NavPage.Home,
            Seo = seo,
            HeroTitle = _settings.SiteName,
            HeroSubtitle = _settings.Tagline,
            HeroDescription = "I build scalable, maintainable web applications with ASP.NET Core and modern front-end practices. Passionate about clean code, performance, and delivering exceptional user experiences.",
            Highlights =
            [
                "5+ years building enterprise web applications",
                "Expertise in ASP.NET Core, C#, and cloud-native solutions",
                "Strong focus on clean architecture and testable code"
            ]
        };
    }

    public AboutViewModel GetAboutPage()
    {
        var seo = CreateSeo(
            $"About | {_settings.SiteName}",
            $"Learn more about {_settings.SiteName}, background, interests, and professional journey.",
            "about, developer biography, software engineer",
            "/about");

        return new AboutViewModel
        {
            ActivePage = NavPage.About,
            Seo = seo,
            Introduction = "I'm a software developer specializing in ASP.NET Core and full-stack web development. I enjoy turning complex problems into simple, elegant solutions. When I'm not coding, you'll find me exploring new technologies, contributing to open source, or sharing knowledge with the developer community.",
            Interests =
            [
                "Web Development",
                "Cloud Architecture",
                "Open Source",
                "Technical Writing",
                "Mentoring"
            ],
            Facts =
            [
                new AboutFactViewModel { Label = "Location", Value = _settings.Location, Icon = "bi-geo-alt" },
                new AboutFactViewModel { Label = "Email", Value = _settings.Email, Icon = "bi-envelope" },
                new AboutFactViewModel { Label = "Experience", Value = "5+ Years", Icon = "bi-briefcase" },
                new AboutFactViewModel { Label = "Availability", Value = "Open to Opportunities", Icon = "bi-check-circle" }
            ]
        };
    }

    public SkillsViewModel GetSkillsPage()
    {
        var seo = CreateSeo(
            $"Skills | {_settings.SiteName}",
            "Technical skills including ASP.NET Core, C#, JavaScript, cloud platforms, and development tools.",
            "skills, asp.net core, c#, javascript, azure",
            "/skills");

        return new SkillsViewModel
        {
            ActivePage = NavPage.Skills,
            Seo = seo,
            PageDescription = "A snapshot of the technologies and tools I use to build reliable, high-quality software.",
            Categories =
            [
                new SkillCategoryViewModel
                {
                    Name = "Backend",
                    Icon = "bi-server",
                    Skills =
                    [
                        new SkillItemViewModel { Name = "ASP.NET Core", Proficiency = 95 },
                        new SkillItemViewModel { Name = "C#", Proficiency = 95 },
                        new SkillItemViewModel { Name = "Entity Framework Core", Proficiency = 90 },
                        new SkillItemViewModel { Name = "RESTful APIs", Proficiency = 92 },
                        new SkillItemViewModel { Name = "SQL Server", Proficiency = 85 }
                    ]
                },
                new SkillCategoryViewModel
                {
                    Name = "Frontend",
                    Icon = "bi-window",
                    Skills =
                    [
                        new SkillItemViewModel { Name = "HTML5 & CSS3", Proficiency = 90 },
                        new SkillItemViewModel { Name = "JavaScript", Proficiency = 85 },
                        new SkillItemViewModel { Name = "Bootstrap", Proficiency = 88 },
                        new SkillItemViewModel { Name = "Razor Pages / MVC", Proficiency = 92 }
                    ]
                },
                new SkillCategoryViewModel
                {
                    Name = "DevOps & Tools",
                    Icon = "bi-gear",
                    Skills =
                    [
                        new SkillItemViewModel { Name = "Git & GitHub", Proficiency = 92 },
                        new SkillItemViewModel { Name = "Azure", Proficiency = 80 },
                        new SkillItemViewModel { Name = "Docker", Proficiency = 75 },
                        new SkillItemViewModel { Name = "CI/CD", Proficiency = 82 }
                    ]
                },
                new SkillCategoryViewModel
                {
                    Name = "Practices",
                    Icon = "bi-lightbulb",
                    Skills =
                    [
                        new SkillItemViewModel { Name = "Clean Architecture", Proficiency = 88 },
                        new SkillItemViewModel { Name = "Unit Testing", Proficiency = 85 },
                        new SkillItemViewModel { Name = "Agile / Scrum", Proficiency = 90 },
                        new SkillItemViewModel { Name = "Code Review", Proficiency = 92 }
                    ]
                }
            ]
        };
    }

    public ExperienceViewModel GetExperiencePage()
    {
        var seo = CreateSeo(
            $"Experience | {_settings.SiteName}",
            "Professional work history, roles, and accomplishments.",
            "experience, work history, software developer jobs",
            "/experience");

        return new ExperienceViewModel
        {
            ActivePage = NavPage.Experience,
            Seo = seo,
            PageDescription = "My professional journey building software for teams and clients across various industries.",
            Items =
            [
                new ExperienceItemViewModel
                {
                    Title = "Senior Software Developer",
                    Company = "Tech Company Inc.",
                    Location = "Remote",
                    Period = "2022 — Present",
                    Description = "Lead development of customer-facing web applications using ASP.NET Core and Azure.",
                    Achievements =
                    [
                        "Architected a microservices migration reducing deployment time by 40%",
                        "Mentored junior developers and established code review standards",
                        "Implemented automated testing increasing coverage from 45% to 85%"
                    ],
                    Technologies = ["ASP.NET Core", "Azure", "SQL Server", "React"]
                },
                new ExperienceItemViewModel
                {
                    Title = "Software Developer",
                    Company = "Digital Solutions Ltd.",
                    Location = "City, Country",
                    Period = "2019 — 2022",
                    Description = "Developed and maintained enterprise web applications for financial services clients.",
                    Achievements =
                    [
                        "Built RESTful APIs serving 10K+ daily active users",
                        "Optimized database queries improving page load times by 35%",
                        "Collaborated with cross-functional teams in Agile sprints"
                    ],
                    Technologies = ["ASP.NET MVC", "C#", "JavaScript", "PostgreSQL"]
                },
                new ExperienceItemViewModel
                {
                    Title = "Junior Developer",
                    Company = "Startup Hub",
                    Location = "City, Country",
                    Period = "2018 — 2019",
                    Description = "Contributed to full-stack development of SaaS products in a fast-paced startup environment.",
                    Achievements =
                    [
                        "Developed features for a multi-tenant SaaS platform",
                        "Participated in daily standups and sprint planning",
                        "Fixed critical bugs and improved application stability"
                    ],
                    Technologies = ["ASP.NET Core", "Bootstrap", "Git"]
                }
            ]
        };
    }

    public ProjectsViewModel GetProjectsPage()
    {
        var seo = CreateSeo(
            $"Projects | {_settings.SiteName}",
            "Featured software projects, open source contributions, and portfolio work.",
            "projects, portfolio, web applications, open source",
            "/projects");

        return new ProjectsViewModel
        {
            ActivePage = NavPage.Projects,
            Seo = seo,
            PageDescription = "Selected projects that showcase my approach to problem-solving and software craftsmanship.",
            Projects =
            [
                new ProjectItemViewModel
                {
                    Name = "E-Commerce Platform",
                    Description = "A scalable online store built with ASP.NET Core, featuring product catalog, cart, and payment integration.",
                    Technologies = ["ASP.NET Core", "EF Core", "Stripe", "Bootstrap"],
                    LiveUrl = "#",
                    SourceUrl = "#"
                },
                new ProjectItemViewModel
                {
                    Name = "Task Management API",
                    Description = "RESTful API for team task tracking with JWT authentication, role-based access, and Swagger documentation.",
                    Technologies = ["ASP.NET Core", "JWT", "SQL Server", "xUnit"],
                    LiveUrl = "#",
                    SourceUrl = "#"
                },
                new ProjectItemViewModel
                {
                    Name = "Developer Blog",
                    Description = "Personal blog platform with markdown support, SEO optimization, and responsive design.",
                    Technologies = ["ASP.NET Core MVC", "Razor", "Bootstrap 5"],
                    LiveUrl = "#",
                    SourceUrl = "#"
                },
                new ProjectItemViewModel
                {
                    Name = "Weather Dashboard",
                    Description = "Real-time weather dashboard consuming external APIs with caching and clean UI components.",
                    Technologies = ["ASP.NET Core", "JavaScript", "Chart.js", "Redis"],
                    LiveUrl = "#",
                    SourceUrl = "#"
                }
            ]
        };
    }

    public ContactViewModel GetContactPage()
    {
        var seo = CreateSeo(
            $"Contact | {_settings.SiteName}",
            $"Get in touch with {_settings.SiteName} for collaborations, opportunities, or inquiries.",
            "contact, hire developer, email",
            "/contact");

        return new ContactViewModel
        {
            ActivePage = NavPage.Contact,
            Seo = seo,
            PageDescription = "Have a project in mind or want to connect? I'd love to hear from you.",
            Email = _settings.Email,
            Phone = _settings.Phone,
            Location = _settings.Location,
            GitHubUrl = _settings.GitHubUrl,
            LinkedInUrl = _settings.LinkedInUrl,
            Methods =
            [
                new ContactMethodViewModel
                {
                    Label = "Email",
                    Value = _settings.Email,
                    Icon = "bi-envelope",
                    Url = $"mailto:{_settings.Email}"
                },
                new ContactMethodViewModel
                {
                    Label = "Phone",
                    Value = _settings.Phone,
                    Icon = "bi-telephone",
                    Url = $"tel:{_settings.Phone.Replace(" ", "").Replace("(", "").Replace(")", "").Replace("-", "")}"
                },
                new ContactMethodViewModel
                {
                    Label = "Location",
                    Value = _settings.Location,
                    Icon = "bi-geo-alt"
                },
                new ContactMethodViewModel
                {
                    Label = "GitHub",
                    Value = "github.com/yourusername",
                    Icon = "bi-github",
                    Url = _settings.GitHubUrl
                },
                new ContactMethodViewModel
                {
                    Label = "LinkedIn",
                    Value = "linkedin.com/in/yourusername",
                    Icon = "bi-linkedin",
                    Url = _settings.LinkedInUrl
                }
            ]
        };
    }

    public ResumeViewModel GetResumePage()
    {
        var seo = CreateSeo(
            $"Resume | {_settings.SiteName}",
            $"Download or view the resume of {_settings.SiteName}.",
            "resume, cv, download",
            "/resume");

        return new ResumeViewModel
        {
            ActivePage = NavPage.Resume,
            Seo = seo,
            PageDescription = "A concise overview of my education, experience, and qualifications.",
            ResumePdfUrl = "/documents/resume.pdf",
            Sections =
            [
                new ResumeSectionViewModel
                {
                    Title = "Summary",
                    Entries =
                    [
                        new ResumeEntryViewModel
                        {
                            Heading = _settings.Tagline,
                            Subheading = _settings.SiteName,
                            Details =
                            [
                                "Experienced software developer with a strong background in ASP.NET Core and full-stack web development.",
                                "Proven track record of delivering scalable solutions and mentoring development teams."
                            ]
                        }
                    ]
                },
                new ResumeSectionViewModel
                {
                    Title = "Experience",
                    Entries =
                    [
                        new ResumeEntryViewModel
                        {
                            Heading = "Senior Software Developer",
                            Subheading = "Tech Company Inc.",
                            Period = "2022 — Present",
                            Details = ["Lead ASP.NET Core development", "Azure cloud architecture", "Team mentorship"]
                        },
                        new ResumeEntryViewModel
                        {
                            Heading = "Software Developer",
                            Subheading = "Digital Solutions Ltd.",
                            Period = "2019 — 2022",
                            Details = ["Enterprise web applications", "API development", "Database optimization"]
                        }
                    ]
                },
                new ResumeSectionViewModel
                {
                    Title = "Education",
                    Entries =
                    [
                        new ResumeEntryViewModel
                        {
                            Heading = "Bachelor of Science in Computer Science",
                            Subheading = "University Name",
                            Period = "2014 — 2018",
                            Details = ["Relevant coursework: Algorithms, Data Structures, Software Engineering"]
                        }
                    ]
                },
                new ResumeSectionViewModel
                {
                    Title = "Certifications",
                    Entries =
                    [
                        new ResumeEntryViewModel
                        {
                            Heading = "Microsoft Certified: Azure Developer Associate",
                            Subheading = "Microsoft",
                            Period = "2023",
                            Details = []
                        }
                    ]
                }
            ]
        };
    }
}
