using FirstMVCApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace FirstMVCApp.Controllers;

public class CustomerController : Controller
{
    private readonly List<Customer> _customers;
    public CustomerController()
    {
        _customers = new()
        {
            new Customer { CustomerId = 1, CustomerName  = "John Doe", City = "New York", Dob = 1990 },
            new Customer { CustomerId = 2, CustomerName = "Jane Smith", City = "Los Angeles", Dob = 1985 },
            new Customer { CustomerId = 3, CustomerName = "Michael Johnson", City = "Chicago", Dob = 1988 }
        };
    }
    public IActionResult Index()
    {
        return Content("<h1>Welcome to Bajaj Finserv</h1><hr><h6>Customer Details</h6>", "text/html");
    }
    public IActionResult File()
    {
        return File("~/css/site.css", "text/css");
    }
    public IActionResult Data()
    {
        return Json(_customers);
    }
    public IActionResult Office()
    {
        return View();
    }
    public IActionResult List()
    {
        //ViewBag.PageTitle = "Welcome to Bajaj Employee List";
        //ViewBag.PageSubTitle = "Core Development members of ODC ! Pune";
        //ViewData["PageTitle"] = "Welcome to Bajaj Employee List";
        //ViewData["PageSubTitle"] = "Core Development members of ODC ! Bangalore";
        TempData["PageTitle"] = "Welcome to Bajaj Employee List";
        TempData["PageSubTitle"] = "Core Development members of ODC ! ABC";
        return View(_customers);
    }

    public IActionResult Chennai()
    {
        ViewBag.One= "this is ViewBag";
        ViewData["Two"] = "this is ViewData";
        TempData["Three"] = "this is TempData";
        return RedirectToAction("Bangalore");
        
    }
    public IActionResult Bangalore()
    {
        return View();
    }
}
