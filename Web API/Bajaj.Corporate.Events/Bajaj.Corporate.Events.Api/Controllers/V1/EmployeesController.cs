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
public class EmployeesController(EmployeesService _employeesService) : ControllerBase
{
    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<ActionResult<List<Employee>>> Get()
    {
        var employees = await _employeesService.GetAllEmployeesAsync();
        if (employees.Count > 0)
        {
            return Ok(employees);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Employee>> Get(int id)
    {
        var employee = await _employeesService.GetEmployeeDetailsAsync(id);
        if (employee != null)
        {
            return Ok(employee);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet("organization/{organizationId:int}")]
    public async Task<ActionResult<List<Employee>>> GetByOrganization(int organizationId)
    {
        var employees = await _employeesService.GetEmployeesByOrganizationAsync(organizationId);
        if (employees.Count > 0)
        {
            return Ok(employees);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet("department/{departmentId:int}")]
    public async Task<ActionResult<List<Employee>>> GetByDepartment(int departmentId)
    {
        var employees = await _employeesService.GetEmployeesByDepartmentAsync(departmentId);
        if (employees.Count > 0)
        {
            return Ok(employees);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet("user/{userId:int}")]
    public async Task<ActionResult<Employee>> GetByUser(int userId)
    {
        var employee = await _employeesService.GetEmployeeByUserIdAsync(userId);
        if (employee != null)
        {
            return Ok(employee);
        }
        return NoContent();
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<ActionResult<int>> Post(Employee employee)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { Message = "Model Validation failed! Please Retry!" });
        }

        int result = await _employeesService.RegisterNewEmployeeAsync(employee);
        if (result > 0)
        {
            return CreatedAtAction("Get", new { id = employee.Id }, employee);
        }
        return BadRequest(new { Message = "Employee Creation Failed! Please verify OrganizationId, DepartmentId, and UserId!" });
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<Employee>> Put(int id, Employee employee)
    {
        if (!ModelState.IsValid || id != employee.Id)
        {
            return BadRequest(new { Message = "Model Validation failed! Please Retry!" });
        }

        int result = await _employeesService.ModifyEmployeeAsync(employee);
        if (result > 0)
        {
            return Ok(employee);
        }
        return BadRequest(new { Message = "Employee Update Failed! Please verify OrganizationId, DepartmentId, and UserId!" });
    }

    [MapToApiVersion("1.0")]
    [Authorize(Roles = "Administrator")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        int result = await _employeesService.RemoveEmployeeAsync(id);
        if (result > 0)
        {
            return Ok(new { Message = "Employee deleted successfully." });
        }
        return NotFound(new { Message = "Employee not found." });
    }
}
