using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;
using PO.Models;

namespace PO.Api.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuppliersController(SuppliersService _suppliersService) : ControllerBase
    {
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [HttpGet]
        public async Task<ActionResult<List<Supplier>>> Get()
        {
            var suppliers = await _suppliersService.GetAllAsync();
            if (suppliers.Count > 0)
            {
                return Ok(suppliers);
            }
            return NoContent();
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Supplier>> Get(int id)
        {
            var supplier = await _suppliersService.GetByIdAsync(id);
            if (supplier != null)
            {
                return Ok(supplier);
            }
            return NoContent();
        }

        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost]
        public async Task<ActionResult<Supplier>> Post(Supplier supplier)
        {
            if (ModelState.IsValid)
            {
                int result = await _suppliersService.AddAsync(supplier);
                if (result > 0)
                {
                    return CreatedAtAction("Get", new { id = supplier.SupplierId }, supplier);
                }
                return BadRequest(new
                {
                    Message = "Supplier registration failed! Please retry."
                });
            }
            return BadRequest(new
            {
                Message = "Please check your model for one or more validation issues!"
            });
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut]
        public async Task<ActionResult<Supplier>> Put(Supplier supplier)
        {
            if (ModelState.IsValid)
            {
                int result = await _suppliersService.UpdateAsync(supplier);
                if (result > 0)
                {
                    return NoContent();
                }
                return BadRequest(new
                {
                    Message = "Supplier update failed! Please retry."
                });
            }
            return BadRequest(new
            {
                Message = "Please check your model for one or more validation issues!"
            });
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{supplierId:int}")]
        public async Task<ActionResult<Supplier>> Delete(int supplierId)
        {
            int result = await _suppliersService.DeleteAsync(supplierId);
            if (result > 0)
            {
                return NoContent();
            }
            return BadRequest(new
            {
                Message = "Supplier deletion failed! Please retry."
            });
        }
    }
}
