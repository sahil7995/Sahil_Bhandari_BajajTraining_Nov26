using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;
using PO.Models;

namespace PO.Api.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderDetailsController(OrderDetailsService _orderDetailsService) : ControllerBase
    {
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [HttpGet]
        public async Task<ActionResult<List<OrderDetail>>> Get()
        {
            var orderDetails = await _orderDetailsService.GetAllAsync();
            if (orderDetails.Count > 0)
            {
                return Ok(orderDetails);
            }
            return NoContent();
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<OrderDetail>> Get(int id)
        {
            var orderDetail = await _orderDetailsService.GetByIdAsync(id);
            if (orderDetail != null)
            {
                return Ok(orderDetail);
            }
            return NoContent();
        }

        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost]
        public async Task<ActionResult<OrderDetail>> Post(OrderDetail orderDetail)
        {
            if (ModelState.IsValid)
            {
                int result = await _orderDetailsService.AddAsync(orderDetail);
                if (result > 0)
                {
                    return CreatedAtAction("Get", new { id = orderDetail.OrderDetailId }, orderDetail);
                }
                return BadRequest(new
                {
                    Message = "Order detail creation failed! Please retry."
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
        public async Task<ActionResult<OrderDetail>> Put(OrderDetail orderDetail)
        {
            if (ModelState.IsValid)
            {
                int result = await _orderDetailsService.UpdateAsync(orderDetail);
                if (result > 0)
                {
                    return NoContent();
                }
                return BadRequest(new
                {
                    Message = "Order detail update failed! Please retry."
                });
            }
            return BadRequest(new
            {
                Message = "Please check your model for one or more validation issues!"
            });
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{orderDetailId:int}")]
        public async Task<ActionResult<OrderDetail>> Delete(int orderDetailId)
        {
            int result = await _orderDetailsService.DeleteAsync(orderDetailId);
            if (result > 0)
            {
                return NoContent();
            }
            return BadRequest(new
            {
                Message = "Order detail deletion failed! Please retry."
            });
        }
    }
}
