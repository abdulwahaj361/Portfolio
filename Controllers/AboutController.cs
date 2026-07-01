using Microsoft.AspNetCore.Mvc;
using Portfolio.Services;
using Portfolio.ViewModels;

namespace Portfolio.Controllers;

public class AboutController : Controller
{
    private readonly IPortfolioDataService _dataService;

    public AboutController(IPortfolioDataService dataService)
    {
        _dataService = dataService;
    }

    [Route("about")]
    public IActionResult Index()
    {
        var model = _dataService.GetAboutPage();
        ViewData["Layout"] = _dataService.GetLayoutData(model.ActivePage, model.Seo);
        return View(model);
    }
}
