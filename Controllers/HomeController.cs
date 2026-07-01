using Microsoft.AspNetCore.Mvc;
using Portfolio.Services;
using Portfolio.ViewModels;

namespace Portfolio.Controllers;

public class HomeController : Controller
{
    private readonly IPortfolioDataService _dataService;
    private readonly ILogger<HomeController> _logger;

    public HomeController(IPortfolioDataService dataService, ILogger<HomeController> logger)
    {
        _dataService = dataService;
        _logger = logger;
    }

    [Route("")]
    [Route("home")]
    public IActionResult Index()
    {
        var model = _dataService.GetHomePage();
        SetLayout(model);
        return View(model);
    }

    [Route("error")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        var seo = _dataService.CreateSeo(
            "Error | Portfolio",
            "An unexpected error occurred.",
            "error",
            "/error");

        var layout = _dataService.GetLayoutData(NavPage.Home, seo);
        SetLayoutFromLayoutModel(layout);

        return View(new ErrorViewModel
        {
            RequestId = HttpContext.TraceIdentifier
        });
    }

    [Route("not-found")]
    public IActionResult NotFoundPage()
    {
        Response.StatusCode = StatusCodes.Status404NotFound;

        var seo = _dataService.CreateSeo(
            "Page Not Found | Portfolio",
            "The page you are looking for could not be found.",
            "404, not found",
            "/not-found");

        var layout = _dataService.GetLayoutData(NavPage.Home, seo);
        SetLayoutFromLayoutModel(layout);

        return View("NotFound");
    }

    private void SetLayout(PageViewModelBase model) =>
        SetLayoutFromLayoutModel(_dataService.GetLayoutData(model.ActivePage, model.Seo));

    private void SetLayoutFromLayoutModel(LayoutViewModel layout) =>
        ViewData["Layout"] = layout;
}
