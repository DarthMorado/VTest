using Microsoft.AspNetCore.Mvc;

namespace VTest.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
}
