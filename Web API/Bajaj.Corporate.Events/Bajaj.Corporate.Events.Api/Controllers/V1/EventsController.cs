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
public class EventsController(EventsService _eventsService) : ControllerBase
{
    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<ActionResult<List<Event>>> Get()
    {
        var events = await _eventsService.GetAllEventsAsync();
        if (events.Count > 0)
        {
            return Ok(events);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Event>> Get(int id)
    {
        var ev = await _eventsService.GetEventDetailsAsync(id);
        if (ev != null)
        {
            return Ok(ev);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet("organization/{organizationId:int}")]
    public async Task<ActionResult<List<Event>>> GetByOrganization(int organizationId)
    {
        var events = await _eventsService.GetEventsByOrganizationAsync(organizationId);
        if (events.Count > 0)
        {
            return Ok(events);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet("category/{categoryId:int}")]
    public async Task<ActionResult<List<Event>>> GetByCategory(int categoryId)
    {
        var events = await _eventsService.GetEventsByCategoryAsync(categoryId);
        if (events.Count > 0)
        {
            return Ok(events);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet("venue/{venueId:int}")]
    public async Task<ActionResult<List<Event>>> GetByVenue(int venueId)
    {
        var events = await _eventsService.GetEventsByVenueAsync(venueId);
        if (events.Count > 0)
        {
            return Ok(events);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet("organizer/{organizerId:int}")]
    public async Task<ActionResult<List<Event>>> GetByOrganizer(int organizerId)
    {
        var events = await _eventsService.GetEventsByOrganizerAsync(organizerId);
        if (events.Count > 0)
        {
            return Ok(events);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<ActionResult<int>> Post(Event ev)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { Message = "Model Validation failed! Please Retry!" });
        }

        int result = await _eventsService.RegisterNewEventAsync(ev);
        if (result > 0)
        {
            return CreatedAtAction("Get", new { id = ev.Id }, ev);
        }
        return BadRequest(new { Message = "Event Creation Failed! Please verify Organization, Category, Venue availability, Organizer, and date range." });
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<Event>> Put(int id, Event ev)
    {
        if (!ModelState.IsValid || id != ev.Id)
        {
            return BadRequest(new { Message = "Model Validation failed! Please Retry!" });
        }

        int result = await _eventsService.ModifyEventAsync(ev);
        if (result > 0)
        {
            return Ok(ev);
        }
        return BadRequest(new { Message = "Event Update Failed! Please verify Organization, Category, Venue availability, Organizer, and date range." });
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        int result = await _eventsService.RemoveEventAsync(id);
        if (result > 0)
        {
            return Ok(new { Message = "Event deleted successfully." });
        }
        return NotFound(new { Message = "Event not found." });
    }
}
