using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;
using PO.Models;

namespace PO.Api.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController(
        CustomersService _customersService,
        CustomerPaginationService _customerPaginationService) : ControllerBase
    {
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("paged")]
        public async Task<ActionResult<PagedResult<Customer>>> GetPaged([FromQuery] PaginationQuery query)
        {
            var result = await _customerPaginationService.GetPagedAsync(query);
            return Ok(result);
        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [HttpGet]
        public async Task<ActionResult<List<Customer>>> Get()
        {
            var customers = await _customersService.GetAllAsync();
                if (customers.Count > 0)
            {
                return Ok(customers);
            }
            else
            {
                return NoContent();
            }
        }


        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<List<Customer>>> Get(int id)
        {
            var customers = await _customersService.GetByIdAsync(id);
            if (customers !=null)
            {
                return Ok(customers);
            }
            else
            {
                return NoContent();
            }
        }
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost]
        public async Task<ActionResult<Customer>> Post(Customer customer)
        {
            if (ModelState.IsValid)
            {
                int result = await _customersService.AddAsync(customer);
                if (result > 0)
                {
                    return CreatedAtAction("Get",new {id=customer.CustomerId}, customer);
                }
                else
                {
                    return BadRequest(new 
                    {
                            Message="Customer Registration Failed! Please Retry"
                    });
                }
            }
            return BadRequest(new
            {
                Message="please check your model for one or more validation issues!"
            });
        }
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut]
        public async Task<ActionResult<Customer>> Put(Customer customer)
        {
            if (ModelState.IsValid)
            {
                int result = await _customersService.UpdateAsync(customer);
                if (result > 0)
                {
                    return NoContent();
                }
                else
                {
                    return BadRequest(new
                    {
                        Message = "Customer Updation Failed! Please Retry"
                    });
                }
            }
            return BadRequest(new
            {
                Message = "please check your model for one or more validation issues!"
            });
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{customerId:int}")]
        public async Task<ActionResult<Customer>> Delete(int customerId)
        {
            
                int result = await _customersService.DeleteAsync(customerId);
                if (result > 0)
                {
                    return NoContent();
                }
                else
                {
                    return BadRequest(new
                    {
                        Message = "Customer Deletion Failed! Please Retry"
                    });
                }
            
        }
    }
}
