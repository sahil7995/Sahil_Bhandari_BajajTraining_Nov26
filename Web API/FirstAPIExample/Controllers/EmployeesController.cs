using FirstAPIExample.Models;
using Microsoft.AspNetCore.Mvc;

namespace FirstAPIExample.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EmployeesController : ControllerBase
{
    private readonly List<Employee> _employees;

    public EmployeesController()
    {
        _employees = new List<Employee>()
        {
            new() { EmployeeID = 2001, EmployeeName = "Rohan Sharma",City="Pune" ,State = "Maharashtra", Country = "India" },
            new() { EmployeeID = 2002, EmployeeName = "Priya Nair",City="Chennai" , State = "Karnataka", Country = "India" },
            new() { EmployeeID = 2003, EmployeeName = "Alex Miller",City="Berlin" , State = "Bavaria", Country = "Germany" },
            new() { EmployeeID = 2004, EmployeeName = "Sarah Jenkins",City="Austria" , State = "England", Country = "UK" }
        };
    }

    [HttpGet]
    public List<Employee> Get()
    {
        return _employees;
    }

    [HttpGet("{id:int}")]
    public Employee? Get(int id)
    {
        return _employees.Find(e => e.EmployeeID == id);
    }

    [HttpGet("{country:alpha}")]
    public List<Employee> Get(string country)
    {
        return _employees.Where(c => c.Country == country).ToList();
    }
}