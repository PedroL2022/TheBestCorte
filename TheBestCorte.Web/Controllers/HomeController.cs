using Microsoft.AspNetCore.Mvc;

namespace TheBestCorte.Web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
}
