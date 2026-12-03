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
public class EventSessionsController(EventSessionsService _sessionsService) : ControllerBase
{
    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<ActionResult<List<EventSession>>> Get()
    {
        var sessions = await _sessionsService.GetAllSessionsAsync();
        if (sessions.Count > 0)
        {
            return Ok(sessions);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<EventSession>> Get(int id)
    {
        var session = await _sessionsService.GetSessionDetailsAsync(id);
        if (session != null)
        {
            return Ok(session);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet("event/{eventId:int}")]
    public async Task<ActionResult<List<EventSession>>> GetByEvent(int eventId)
    {
        var sessions = await _sessionsService.GetSessionsByEventAsync(eventId);
        if (sessions.Count > 0)
        {
            return Ok(sessions);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<ActionResult<int>> Post(EventSession session)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { Message = "Model Validation failed! Please Retry!" });
        }

        int result = await _sessionsService.RegisterNewSessionAsync(session);
        if (result > 0)
        {
            return CreatedAtAction("Get", new { id = session.Id }, session);
        }
        return BadRequest(new { Message = "Event Session Creation Failed! Please verify EventId and time range." });
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<EventSession>> Put(int id, EventSession session)
    {
        if (!ModelState.IsValid || id != session.Id)
        {
            return BadRequest(new { Message = "Model Validation failed! Please Retry!" });
        }

        int result = await _sessionsService.ModifySessionAsync(session);
        if (result > 0)
        {
            return Ok(session);
        }
        return BadRequest(new { Message = "Event Session Update Failed! Please verify EventId and time range." });
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        int result = await _sessionsService.RemoveSessionAsync(id);
        if (result > 0)
        {
            return Ok(new { Message = "Event Session deleted successfully." });
        }
        return NotFound(new { Message = "Event Session not found." });
    }
}
