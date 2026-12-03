using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Services;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[Route("api/[controller]")]
[ApiController]
[ApiVersion("1.0")]
public class EventRegistrationsController(EventRegistrationsService _registrationsService) : ControllerBase
{
    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<ActionResult<List<EventRegistration>>> Get()
    {
        var registrations = await _registrationsService.GetAllRegistrationsAsync();
        if (registrations.Count > 0)
        {
            return Ok(registrations);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<EventRegistration>> Get(int id)
    {
        var registration = await _registrationsService.GetRegistrationDetailsAsync(id);
        if (registration != null)
        {
            return Ok(registration);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet("event/{eventId:int}")]
    public async Task<ActionResult<List<EventRegistration>>> GetByEvent(int eventId)
    {
        var registrations = await _registrationsService.GetRegistrationsByEventAsync(eventId);
        if (registrations.Count > 0)
        {
            return Ok(registrations);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet("employee/{employeeId:int}")]
    public async Task<ActionResult<List<EventRegistration>>> GetByEmployee(int employeeId)
    {
        var registrations = await _registrationsService.GetRegistrationsByEmployeeAsync(employeeId);
        if (registrations.Count > 0)
        {
            return Ok(registrations);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<ActionResult<int>> Post(EventRegistration registration)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { Message = "Model Validation failed! Please Retry!" });
        }

        int result = await _registrationsService.RegisterNewRegistrationAsync(registration);
        if (result > 0)
        {
            return CreatedAtAction("Get", new { id = registration.Id }, registration);
        }
        return BadRequest(new { Message = "Event Registration Failed! Please verify EventId, EmployeeId, registration deadline, or duplicate registration." });
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<EventRegistration>> Put(int id, EventRegistration registration)
    {
        if (!ModelState.IsValid || id != registration.Id)
        {
            return BadRequest(new { Message = "Model Validation failed! Please Retry!" });
        }

        int result = await _registrationsService.ModifyRegistrationAsync(registration);
        if (result > 0)
        {
            return Ok(registration);
        }
        return BadRequest(new { Message = "Event Registration Update Failed! Please verify EventId and EmployeeId." });
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        int result = await _registrationsService.RemoveRegistrationAsync(id);
        if (result > 0)
        {
            return Ok(new { Message = "Event Registration deleted successfully." });
        }
        return NotFound(new { Message = "Event Registration not found." });
    }
}
