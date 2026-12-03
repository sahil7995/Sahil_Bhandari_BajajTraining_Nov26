using FirstMVCApp.Models;
using FirstMVCApp.Models.VM;
using Microsoft.AspNetCore.Mvc;

namespace FirstMVCApp.Controllers;

public class EmployeesController : Controller
{
    private readonly List<Employee> _employees;
    private readonly List<Customer> _customers;
    
    public EmployeesController()
    {
        _employees = new()
        {
            new Employee { EmployeeId = 1, EmployeeName = "John Doe", City = "New York" },
            new Employee { EmployeeId = 2, EmployeeName = "Jane Smith", City = "Los Angeles" },
            new Employee { EmployeeId = 3, EmployeeName = "Michael Johnson", City = "Chicago" }
        };
        _customers = new()
        {
            new Customer { CustomerId = 100, CustomerName  = "Pravin", City = "Pune", Dob = 1990 },
            new Customer { CustomerId = 200, CustomerName = " ", City = "Los Angeles", Dob = 1985 },
            new Customer { CustomerId = 3, CustomerName = "Michael Johnson", City = "Chicago", Dob = 1988 }
        };
    }
    public IActionResult Index()
    {
        return Content("<h1>Welcome to Bajaj Finserv</h1><hr><h6>A Core Development Center ! Pune!</h6>","text/html");
    }
    public IActionResult File()
    {
        return File("~/css/site.css", "text/css");
    }
    public IActionResult Data()
    {
        return Json(_employees);
    }
    public IActionResult Office()
    {
        return View();
    }
    public IActionResult List()
    {
        return View(_employees);
    }
    public IActionResult EmployeesCustomers()
    {
        CustomerEmployeeVM customerEmployeeVM = new CustomerEmployeeVM()
        {
            Customers = _customers,
            Employees=_employees
        };
        return View(customerEmployeeVM);
    }
}
