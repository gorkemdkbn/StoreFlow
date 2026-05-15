using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace StoreFlow.ViewComponents;

public class _DailySalesDashboardComponentPartial : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }

}