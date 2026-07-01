using Microsoft.AspNetCore.Mvc;
using Portfolio.Services;
using Portfolio.ViewModels;

namespace Portfolio.Controllers;

public class ContactController : Controller
{
    private readonly IPortfolioDataService _dataService;

    public ContactController(IPortfolioDataService dataService)
    {
        _dataService = dataService;
    }

    [Route("contact")]
    public IActionResult Index()
    {
        var model = _dataService.GetContactPage();
        ViewData["Layout"] = _dataService.GetLayoutData(model.ActivePage, model.Seo);
        return View(model);
    }
}
