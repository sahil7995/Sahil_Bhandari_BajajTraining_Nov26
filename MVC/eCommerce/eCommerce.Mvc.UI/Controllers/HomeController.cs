using eCommerce.Mvc.UI.Filters;
using eCommerce.Mvc.UI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace eCommerce.Mvc.UI.Controllers;

[BajajController]
public class HomeController : Controller
{

    [BajajActionMethod]
    public IActionResult Index()
    {
        HttpContext.Session.SetString("Initialized", "true");
        return View();
    }
    public IActionResult Privacy()
    {
        return View();
    }

    /// <summary>
    /// Test action method to demonstrate how GlobalExceptionMiddleware intercepts unhandled exceptions
    /// </summary>
    public IActionResult TestError()
    {
        throw new InvalidOperationException("This is a simulated test error caught by GlobalExceptionMiddleware!");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
