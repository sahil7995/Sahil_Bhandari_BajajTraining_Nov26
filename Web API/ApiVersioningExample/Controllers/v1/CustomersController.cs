using ApiVersioningExample.Models;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace ApiVersioningExample.Controllers.v1;

[Route("api/v{version:apiVersion}/[controller]")]
[Route("api/[controller]")]

[ApiController]
[ApiVersion("1.0")]
[ApiVersion("1.1")]
public class CustomersController : ControllerBase
{
    private readonly List<Customer> _customers;
    public CustomersController()
    {
        _customers = new List<Customer>()
        {
            new(){CustomerId=1001,ContactName="Pravin",City="Pune"},
            new(){CustomerId=1002,ContactName="Anand",City="Pune"}
        };
    }
    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [HttpGet]
    public ActionResult<List<Customer >> Get()
    {
        return Ok(_customers);
    }

    [MapToApiVersion("1.1")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [HttpGet("{city:alpha}")]
    public ActionResult<List<Customer>> Get(string city)
    {
        return Ok(_customers.Where(c=>c.City==city).ToList());
    }
}
