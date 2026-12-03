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
public class DepartmentsController(DepartmentsService _departmentsService) : ControllerBase
{
    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<ActionResult<List<Department>>> Get()
    {
        var departments = await _departmentsService.GetAllDepartmentsAsync();
        if (departments.Count > 0)
        {
            return Ok(departments);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Department>> Get(int id)
    {
        var department = await _departmentsService.GetDepartmentDetailsAsync(id);
        if (department != null)
        {
            return Ok(department);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet("organization/{organizationId:int}")]
    public async Task<ActionResult<List<Department>>> GetByOrganization(int organizationId)
    {
        var departments = await _departmentsService.GetDepartmentsByOrganizationAsync(organizationId);
        if (departments.Count > 0)
        {
            return Ok(departments);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<ActionResult<int>> Post(Department department)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { Message = "Model Validation failed! Please Retry!" });
        }

        int result = await _departmentsService.RegisterNewDepartmentAsync(department);
        if (result > 0)
        {
            return CreatedAtAction("Get", new { id = department.Id }, department);
        }
        return BadRequest(new { Message = "Department Creation Failed! Please verify OrganizationId and retry!" });
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<Department>> Put(int id, Department department)
    {
        if (!ModelState.IsValid || id != department.Id)
        {
            return BadRequest(new { Message = "Model Validation failed! Please Retry!" });
        }

        int result = await _departmentsService.ModifyDepartmentAsync(department);
        if (result > 0)
        {
            return Ok(department);
        }
        return BadRequest(new { Message = "Department Update Failed! Please verify OrganizationId and retry!" });
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        int result = await _departmentsService.RemoveDepartmentAsync(id);
        if (result > 0)
        {
            return Ok(new { Message = "Department deleted successfully." });
        }
        return NotFound(new { Message = "Department not found." });
    }
}
