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
public class EventFeedbacksController(EventFeedbacksService _feedbacksService) : ControllerBase
{
    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<ActionResult<List<EventFeedback>>> Get()
    {
        var feedbacks = await _feedbacksService.GetAllFeedbacksAsync();
        if (feedbacks.Count > 0)
        {
            return Ok(feedbacks);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<EventFeedback>> Get(int id)
    {
        var feedback = await _feedbacksService.GetFeedbackDetailsAsync(id);
        if (feedback != null)
        {
            return Ok(feedback);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet("event/{eventId:int}")]
    public async Task<ActionResult<List<EventFeedback>>> GetByEvent(int eventId)
    {
        var feedbacks = await _feedbacksService.GetFeedbacksByEventAsync(eventId);
        if (feedbacks.Count > 0)
        {
            return Ok(feedbacks);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet("employee/{employeeId:int}")]
    public async Task<ActionResult<List<EventFeedback>>> GetByEmployee(int employeeId)
    {
        var feedbacks = await _feedbacksService.GetFeedbacksByEmployeeAsync(employeeId);
        if (feedbacks.Count > 0)
        {
            return Ok(feedbacks);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<ActionResult<int>> Post(EventFeedback feedback)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { Message = "Model Validation failed! Please Retry!" });
        }

        int result = await _feedbacksService.RegisterNewFeedbackAsync(feedback);
        if (result > 0)
        {
            return CreatedAtAction("Get", new { id = feedback.Id }, feedback);
        }
        return BadRequest(new { Message = "Event Feedback Submission Failed! Please verify EventId and EmployeeId." });
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<EventFeedback>> Put(int id, EventFeedback feedback)
    {
        if (!ModelState.IsValid || id != feedback.Id)
        {
            return BadRequest(new { Message = "Model Validation failed! Please Retry!" });
        }

        int result = await _feedbacksService.ModifyFeedbackAsync(feedback);
        if (result > 0)
        {
            return Ok(feedback);
        }
        return BadRequest(new { Message = "Event Feedback Update Failed! Please verify EventId and EmployeeId." });
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        int result = await _feedbacksService.RemoveFeedbackAsync(id);
        if (result > 0)
        {
            return Ok(new { Message = "Event Feedback deleted successfully." });
        }
        return NotFound(new { Message = "Event Feedback not found." });
    }
}
