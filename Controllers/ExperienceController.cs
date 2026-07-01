using Microsoft.AspNetCore.Mvc;
using Portfolio.Services;
using Portfolio.ViewModels;

namespace Portfolio.Controllers;

public class ExperienceController : Controller
{
    private readonly IPortfolioDataService _dataService;

    public ExperienceController(IPortfolioDataService dataService)
    {
        _dataService = dataService;
    }

    [Route("experience")]
    public IActionResult Index()
    {
        var model = _dataService.GetExperiencePage();
        ViewData["Layout"] = _dataService.GetLayoutData(model.ActivePage, model.Seo);
        return View(model);
    }
}
