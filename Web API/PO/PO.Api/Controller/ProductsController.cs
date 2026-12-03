using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;
using PO.Models;

namespace PO.Api.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(
        ProductsService _productsService,
        ProductPaginationService _productPaginationService) : ControllerBase
    {
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("paged")]
        public async Task<ActionResult<PagedResult<Product>>> GetPaged([FromQuery] PaginationQuery query)
        {
            var result = await _productPaginationService.GetPagedAsync(query);
            return Ok(result);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [HttpGet]
        public async Task<ActionResult<List<Product>>> Get()
        {
            var products = await _productsService.GetAllAsync();
            if (products.Count > 0)
            {
                return Ok(products);
            }
            return NoContent();
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Product>> Get(int id)
        {
            var product = await _productsService.GetByIdAsync(id);
            if (product != null)
            {
                return Ok(product);
            }
            return NoContent();
        }

        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost]
        public async Task<ActionResult<Product>> Post(Product product)
        {
            if (ModelState.IsValid)
            {
                int result = await _productsService.AddAsync(product);
                if (result > 0)
                {
                    return CreatedAtAction("Get", new { id = product.ProductId }, product);
                }
                return BadRequest(new
                {
                    Message = "Product creation failed! Please retry."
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
        public async Task<ActionResult<Product>> Put(Product product)
        {
            if (ModelState.IsValid)
            {
                int result = await _productsService.UpdateAsync(product);
                if (result > 0)
                {
                    return NoContent();
                }
                return BadRequest(new
                {
                    Message = "Product update failed! Please retry."
                });
            }
            return BadRequest(new
            {
                Message = "Please check your model for one or more validation issues!"
            });
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{productId:int}")]
        public async Task<ActionResult<Product>> Delete(int productId)
        {
            int result = await _productsService.DeleteAsync(productId);
            if (result > 0)
            {
                return NoContent();
            }
            return BadRequest(new
            {
                Message = "Product deletion failed! Please retry."
            });
        }
    }
}
