using FirstAPIExample.Models;
using Microsoft.AspNetCore.Mvc;

namespace FirstAPIExample.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CustomersController : ControllerBase
{

    private readonly List<Customer> _customers;
    public CustomersController()
    {
        _customers = new List<Customer>()
        {
            new() {CustomerID=1001,ContactName="Johan mark",City="London"},
            new() {CustomerID=1002,ContactName="Manish Kumar",City="Pune"},
            new() {CustomerID=1003,ContactName="John Doe",City="Pune"},
            new() {CustomerID=1004,ContactName="Anjala J",City="Berlin"},
        };
    }

    //[HttpGet]
    //[ProducesResponseType(StatusCodes.Status200OK)]
    //[ProducesResponseType(StatusCodes.Status204NoContent)]
    //public IActionResult GetAll()
    //{
    //    if (_customers.Count == 0)
    //    {
    //        return NoContent();
    //    }

    //    return Ok(_customers);
    //}

    //[HttpGet("{id:int}")]
    //[ProducesResponseType(StatusCodes.Status200OK)]
    //[ProducesResponseType(StatusCodes.Status404NotFound)]
    //public IActionResult GetDetails(int id)
    //{
    //    var customer = _customers.Find(c => c.CustomerID == id);
    //    if (customer is null)
    //    {
    //        return NotFound();
    //    }

    //    return Ok(customer);
    //}

    //[HttpGet("{city:alpha}")]
    //[ProducesResponseType(StatusCodes.Status200OK)]
    //[ProducesResponseType(StatusCodes.Status204NoContent)]
    //public IActionResult FindByCity(string city)
    //{
    //    var matches = _customers
    //        .Where(c => c.City==city)
    //        .ToList();

    //    if (matches.Count == 0)
    //    {
    //        return NoContent();
    //    }

    //    return Ok(matches);
    //}

    //[ProducesResponseType(StatusCodes.Status200OK,Type=typeof(List<Customer>))]
    //[ProducesResponseType(StatusCodes.Status204NoContent)]
    //[HttpGet]
    //public IActionResult Get()
    //{
    //    if (_customers.Count > 0)
    //    {
    //        return Ok(_customers);
    //    }
    //    else
    //    {
    //        return NoContent();
    //    }
    //}





    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public ActionResult<List<Customer>> GetAll()
    {
        if (_customers.Count == 0)
        {
            return NoContent();
        }

        return Ok(_customers);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Customer> GetDetails(int id)
    {
        var customer = _customers.Find(c => c.CustomerID == id);
        if (customer is null)
        {
            return NotFound();
        }

        return Ok(customer);
    }

    [HttpGet("{city:alpha}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public ActionResult<List<Customer>> FindByCity(string city)
    {
        var matches = _customers
            .Where(c => c.City==city)
            .ToList();

        if (matches.Count == 0)
        {
            return NoContent();
        }

        return Ok(matches);
    }

    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public ActionResult<List<Customer>> Get()
    {
        if (_customers.Count > 0)
        {
            return Ok(_customers);
        }
        else
        {
            return NoContent();
        }
    }
}
