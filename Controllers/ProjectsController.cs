using Microsoft.AspNetCore.Mvc;
using Portfolio.Services;
using Portfolio.ViewModels;

namespace Portfolio.Controllers;

public class ProjectsController : Controller
{
    private readonly IPortfolioDataService _dataService;

    public ProjectsController(IPortfolioDataService dataService)
    {
        _dataService = dataService;
    }

    [Route("projects")]
    public IActionResult Index()
    {
        var model = _dataService.GetProjectsPage();
        ViewData["Layout"] = _dataService.GetLayoutData(model.ActivePage, model.Seo);
        return View(model);
    }
}
