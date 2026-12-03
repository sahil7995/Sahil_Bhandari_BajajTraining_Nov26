using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Services;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[Route("api/[controller]")]
[ApiController]
[ApiVersion("1.0")]
public class UsersController(UsersService _usersService) : ControllerBase
{
    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<ActionResult<List<User>>> Get()
    {
        var roles = await _usersService.GetAllUserAsync();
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
    public async Task<ActionResult<User>> Get(int id)
    {
        var role = await _usersService.GetUserDetailsAsync(id);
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
    public async Task<ActionResult<int>> Post(User user)
    {
        if (ModelState.IsValid)
        {
            int result = await _usersService.RegisterNewUserAsync(user);
            if (result > 0)
            {
                return CreatedAtAction("Get", new { id = user.UserId }, user);
            }
            else
            {
                return BadRequest(new
                {
                    Message = "User Registration Failed! Please Retry!"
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
