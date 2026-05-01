using Microsoft.AspNetCore.Mvc;

namespace StoreFlow.ViewComponents;

public class _SidebarComponentPartial : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
    
}