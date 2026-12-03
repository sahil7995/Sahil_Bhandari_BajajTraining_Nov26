using Microsoft.EntityFrameworkCore;
using PO.Application.Contracts;
using PO.Dal;
using PO.Models;

namespace PO.Repositories;

public class CategoryRepository : PagedRepositoryBase<Category>, ICategoryRepository
{
    public CategoryRepository(WebApiPoDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<PagedResult<Category>> GetPagedAsync(PaginationQuery query)
    {
        IQueryable<Category> categories = _dbContext.Categories.AsNoTracking();
        bool desc = IsDescending(query.SortOrder);

        categories = query.SortBy?.ToLowerInvariant() switch
        {
            "categoryname" or "name" => desc
                ? categories.OrderByDescending(c => c.CategoryName)
                : categories.OrderBy(c => c.CategoryName),
            _ => desc
                ? categories.OrderByDescending(c => c.CategoryId)
                : categories.OrderBy(c => c.CategoryId)
        };

        return await ToPagedResultAsync(categories, query);
    }
}
