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
public class OrganizationsController(OrganizationsService _organizationsService) : ControllerBase
{
    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<ActionResult<List<Organization>>> Get()
    {
        var organizations = await _organizationsService.GetAllOrganizationsAsync();
        if (organizations.Count > 0)
        {
            return Ok(organizations);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Organization>> Get(int id)
    {
        var organization = await _organizationsService.GetOrganizationDetailsAsync(id);
        if (organization != null)
        {
            return Ok(organization);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet("domain/{domain}")]
    public async Task<ActionResult<Organization>> GetByDomain(string domain)
    {
        var organization = await _organizationsService.GetOrganizationByDomainAsync(domain);
        if (organization != null)
        {
            return Ok(organization);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<ActionResult<int>> Post(Organization organization)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { Message = "Model Validation failed! Please Retry!" });
        }

        int result = await _organizationsService.RegisterNewOrganizationAsync(organization);
        if (result > 0)
        {
            return CreatedAtAction("Get", new { id = organization.Id }, organization);
        }
        return BadRequest(new { Message = "Organization Creation Failed! Please Retry!" });
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<Organization>> Put(int id, Organization organization)
    {
        if (!ModelState.IsValid || id != organization.Id)
        {
            return BadRequest(new { Message = "Model Validation failed! Please Retry!" });
        }

        int result = await _organizationsService.ModifyOrganizationAsync(organization);
        if (result > 0)
        {
            return Ok(organization);
        }
        return BadRequest(new { Message = "Organization Update Failed! Please Retry!" });
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        int result = await _organizationsService.RemoveOrganizationAsync(id);
        if (result > 0)
        {
            return Ok(new { Message = "Organization deleted successfully." });
        }
        return NotFound(new { Message = "Organization not found." });
    }
}
