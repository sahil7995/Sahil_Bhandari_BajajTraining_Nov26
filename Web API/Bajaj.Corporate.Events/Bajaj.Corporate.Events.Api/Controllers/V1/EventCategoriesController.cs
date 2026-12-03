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
public class EventCategoriesController(EventCategoriesService _categoriesService) : ControllerBase
{
    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<ActionResult<List<EventCategory>>> Get()
    {
        var categories = await _categoriesService.GetAllCategoriesAsync();
        if (categories.Count > 0)
        {
            return Ok(categories);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<EventCategory>> Get(int id)
    {
        var category = await _categoriesService.GetCategoryDetailsAsync(id);
        if (category != null)
        {
            return Ok(category);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet("organization/{organizationId:int}")]
    public async Task<ActionResult<List<EventCategory>>> GetByOrganization(int organizationId)
    {
        var categories = await _categoriesService.GetCategoriesByOrganizationAsync(organizationId);
        if (categories.Count > 0)
        {
            return Ok(categories);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<ActionResult<int>> Post(EventCategory category)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { Message = "Model Validation failed! Please Retry!" });
        }

        int result = await _categoriesService.RegisterNewCategoryAsync(category);
        if (result > 0)
        {
            return CreatedAtAction("Get", new { id = category.Id }, category);
        }
        return BadRequest(new { Message = "Event Category Creation Failed! Please verify OrganizationId and retry!" });
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<EventCategory>> Put(int id, EventCategory category)
    {
        if (!ModelState.IsValid || id != category.Id)
        {
            return BadRequest(new { Message = "Model Validation failed! Please Retry!" });
        }

        int result = await _categoriesService.ModifyCategoryAsync(category);
        if (result > 0)
        {
            return Ok(category);
        }
        return BadRequest(new { Message = "Event Category Update Failed! Please verify OrganizationId and retry!" });
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        int result = await _categoriesService.RemoveCategoryAsync(id);
        if (result > 0)
        {
            return Ok(new { Message = "Event Category deleted successfully." });
        }
        return NotFound(new { Message = "Event Category not found." });
    }
}
