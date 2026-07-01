using Microsoft.AspNetCore.Mvc;
using Portfolio.Services;
using Portfolio.ViewModels;

namespace Portfolio.Controllers;

public class ResumeController : Controller
{
    private readonly IPortfolioDataService _dataService;

    public ResumeController(IPortfolioDataService dataService)
    {
        _dataService = dataService;
    }

    [Route("resume")]
    public IActionResult Index()
    {
        var model = _dataService.GetResumePage();
        ViewData["Layout"] = _dataService.GetLayoutData(model.ActivePage, model.Seo);
        return View(model);
    }
}
