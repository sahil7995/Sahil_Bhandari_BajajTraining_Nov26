using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;
using PO.Models;

namespace PO.Api.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class SellersController(SellersService _sellersService) : ControllerBase
    {
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [HttpGet]
        public async Task<ActionResult<List<Seller>>> Get()
        {
            var sellers = await _sellersService.GetAllAsync();
            if (sellers.Count > 0)
            {
                return Ok(sellers);
            }
            return NoContent();
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Seller>> Get(int id)
        {
            var seller = await _sellersService.GetByIdAsync(id);
            if (seller != null)
            {
                return Ok(seller);
            }
            return NoContent();
        }

        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost]
        public async Task<ActionResult<Seller>> Post(Seller seller)
        {
            if (ModelState.IsValid)
            {
                int result = await _sellersService.AddAsync(seller);
                if (result > 0)
                {
                    return CreatedAtAction("Get", new { id = seller.SellerId }, seller);
                }
                return BadRequest(new
                {
                    Message = "Seller registration failed! Please retry."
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
        public async Task<ActionResult<Seller>> Put(Seller seller)
        {
            if (ModelState.IsValid)
            {
                int result = await _sellersService.UpdateAsync(seller);
                if (result > 0)
                {
                    return NoContent();
                }
                return BadRequest(new
                {
                    Message = "Seller update failed! Please retry."
                });
            }
            return BadRequest(new
            {
                Message = "Please check your model for one or more validation issues!"
            });
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{sellerId:int}")]
        public async Task<ActionResult<Seller>> Delete(int sellerId)
        {
            int result = await _sellersService.DeleteAsync(sellerId);
            if (result > 0)
            {
                return NoContent();
            }
            return BadRequest(new
            {
                Message = "Seller deletion failed! Please retry."
            });
        }
    }
}
