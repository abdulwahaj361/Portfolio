using Microsoft.AspNetCore.Mvc;
using Portfolio.ViewModels;

namespace Portfolio.ViewComponents;

public class PageSectionHeaderViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(string title, string subtitle)
    {
        return View(new PageSectionHeaderViewModel
        {
            Title = title,
            Subtitle = subtitle
        });
    }
}
