using Microsoft.AspNetCore.Mvc;

namespace StoreFlow.Controllers;

public class Dashboard : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}