using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;
using PO.Models;

namespace PO.Api.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController(
        CategoriesService _categoriesService,
        CategoryPaginationService _categoryPaginationService) : ControllerBase
    {
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("paged")]
        public async Task<ActionResult<PagedResult<Category>>> GetPaged([FromQuery] PaginationQuery query)
        {
            var result = await _categoryPaginationService.GetPagedAsync(query);
            return Ok(result);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [HttpGet]
        public async Task<ActionResult<List<Category>>> Get()
        {
            var categories = await _categoriesService.GetAllAsync();
            if (categories.Count > 0)
            {
                return Ok(categories);
            }
            return NoContent();
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Category>> Get(int id)
        {
            var category = await _categoriesService.GetByIdAsync(id);
            if (category != null)
            {
                return Ok(category);
            }
            return NoContent();
        }

        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost]
        public async Task<ActionResult<Category>> Post(Category category)
        {
            if (ModelState.IsValid)
            {
                int result = await _categoriesService.AddAsync(category);
                if (result > 0)
                {
                    return CreatedAtAction("Get", new { id = category.CategoryId }, category);
                }
                return BadRequest(new
                {
                    Message = "Category creation failed! Please retry."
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
        public async Task<ActionResult<Category>> Put(Category category)
        {
            if (ModelState.IsValid)
            {
                int result = await _categoriesService.UpdateAsync(category);
                if (result > 0)
                {
                    return NoContent();
                }
                return BadRequest(new
                {
                    Message = "Category update failed! Please retry."
                });
            }
            return BadRequest(new
            {
                Message = "Please check your model for one or more validation issues!"
            });
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{categoryId:int}")]
        public async Task<ActionResult<Category>> Delete(int categoryId)
        {
            int result = await _categoriesService.DeleteAsync(categoryId);
            if (result > 0)
            {
                return NoContent();
            }
            return BadRequest(new
            {
                Message = "Category deletion failed! Please retry."
            });
        }
    }
}
