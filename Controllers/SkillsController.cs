using Microsoft.AspNetCore.Mvc;
using Portfolio.Services;
using Portfolio.ViewModels;

namespace Portfolio.Controllers;

public class SkillsController : Controller
{
    private readonly IPortfolioDataService _dataService;

    public SkillsController(IPortfolioDataService dataService)
    {
        _dataService = dataService;
    }

    [Route("skills")]
    public IActionResult Index()
    {
        var model = _dataService.GetSkillsPage();
        ViewData["Layout"] = _dataService.GetLayoutData(model.ActivePage, model.Seo);
        return View(model);
    }
}
