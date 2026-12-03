using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;
using PO.Models;

namespace PO.Api.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController(OrdersService _ordersService) : ControllerBase
    {
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [HttpGet]
        public async Task<ActionResult<List<Order>>> Get()
        {
            var orders = await _ordersService.GetAllAsync();
            if (orders.Count > 0)
            {
                return Ok(orders);
            }
            return NoContent();
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Order>> Get(int id)
        {
            var order = await _ordersService.GetByIdAsync(id);
            if (order != null)
            {
                return Ok(order);
            }
            return NoContent();
        }

        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost]
        public async Task<ActionResult<Order>> Post(Order order)
        {
            if (ModelState.IsValid)
            {
                int result = await _ordersService.AddAsync(order);
                if (result > 0)
                {
                    return CreatedAtAction("Get", new { id = order.OrderId }, order);
                }
                return BadRequest(new
                {
                    Message = "Order creation failed! Please retry."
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
        public async Task<ActionResult<Order>> Put(Order order)
        {
            if (ModelState.IsValid)
            {
                int result = await _ordersService.UpdateAsync(order);
                if (result > 0)
                {
                    return NoContent();
                }
                return BadRequest(new
                {
                    Message = "Order update failed! Please retry."
                });
            }
            return BadRequest(new
            {
                Message = "Please check your model for one or more validation issues!"
            });
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{orderId:int}")]
        public async Task<ActionResult<Order>> Delete(int orderId)
        {
            int result = await _ordersService.DeleteAsync(orderId);
            if (result > 0)
            {
                return NoContent();
            }
            return BadRequest(new
            {
                Message = "Order deletion failed! Please retry."
            });
        }
    }
}
