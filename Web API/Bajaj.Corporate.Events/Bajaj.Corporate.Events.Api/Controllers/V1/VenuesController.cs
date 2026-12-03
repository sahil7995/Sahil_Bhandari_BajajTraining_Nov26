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
public class VenuesController(VenuesService _venuesService) : ControllerBase
{
    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<ActionResult<List<Venue>>> Get()
    {
        var venues = await _venuesService.GetAllVenuesAsync();
        if (venues.Count > 0)
        {
            return Ok(venues);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Venue>> Get(int id)
    {
        var venue = await _venuesService.GetVenueDetailsAsync(id);
        if (venue != null)
        {
            return Ok(venue);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet("organization/{organizationId:int}")]
    public async Task<ActionResult<List<Venue>>> GetByOrganization(int organizationId)
    {
        var venues = await _venuesService.GetVenuesByOrganizationAsync(organizationId);
        if (venues.Count > 0)
        {
            return Ok(venues);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<ActionResult<int>> Post(Venue venue)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { Message = "Model Validation failed! Please Retry!" });
        }

        int result = await _venuesService.RegisterNewVenueAsync(venue);
        if (result > 0)
        {
            return CreatedAtAction("Get", new { id = venue.Id }, venue);
        }
        return BadRequest(new { Message = "Venue Creation Failed! Please verify OrganizationId and retry!" });
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<Venue>> Put(int id, Venue venue)
    {
        if (!ModelState.IsValid || id != venue.Id)
        {
            return BadRequest(new { Message = "Model Validation failed! Please Retry!" });
        }

        int result = await _venuesService.ModifyVenueAsync(venue);
        if (result > 0)
        {
            return Ok(venue);
        }
        return BadRequest(new { Message = "Venue Update Failed! Please verify OrganizationId and retry!" });
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        int result = await _venuesService.RemoveVenueAsync(id);
        if (result > 0)
        {
            return Ok(new { Message = "Venue deleted successfully." });
        }
        return NotFound(new { Message = "Venue not found." });
    }
}
