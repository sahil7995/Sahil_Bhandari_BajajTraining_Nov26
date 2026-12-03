using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Services;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[Route("api/[controller]")]
[ApiController]
[ApiVersion("1.0")]
//[EnableCors(policyName:"BajajPolicy")]
//[Authorize(Roles ="Administrator")]
public class RolesController(RolesService _rolesService) : ControllerBase
{
    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<ActionResult<List<Role>>> Get()
    {
        var roles = await _rolesService.GetAllRolesAsync();
        if (roles.Count > 0)
        {
            return Ok(roles);
        }
        else
        {
            return NoContent();
        }
    }
    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Role>> Get(int id)
    {
        var role = await _rolesService.GetRoleDetailsAsync(id);
        if (role != null)
        {
            return Ok(role);
        }
        else
        {
            return NoContent();
        }
    }

    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<ActionResult<int>> Post(Role role)
    {
        if (ModelState.IsValid)
        {
            int result = await _rolesService.RegisterNewRoleAsync(role);
            if (result > 0)
            {
                return CreatedAtAction("Get", new { id = role.RoleId }, role);
            }
            else
            {
                return BadRequest(new
                {
                    Message = "Role Registration Failed! Please Retry!"
                });
            }
        }
        else
        {
            return BadRequest(new
            {
                Message = "Model Validation failed! Please Retry!"
            });
        }
    }
}
