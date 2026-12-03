using Microsoft.EntityFrameworkCore;
using PO.Dal;
using PO.Models;

namespace PO.Repositories;

public abstract class PagedRepositoryBase<T> where T : class
{
    protected readonly WebApiPoDbContext _dbContext;

    protected PagedRepositoryBase(WebApiPoDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    protected static bool IsDescending(string? sortOrder)
        => string.Equals(sortOrder, "desc", StringComparison.OrdinalIgnoreCase);

    protected static async Task<PagedResult<T>> ToPagedResultAsync(
        IQueryable<T> query,
        PaginationQuery paginationQuery)
    {
        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((paginationQuery.PageNumber - 1) * paginationQuery.PageSize)
            .Take(paginationQuery.PageSize)
            .ToListAsync();

        return new PagedResult<T>
        {
            Items = items,
            PageNumber = paginationQuery.PageNumber,
            PageSize = paginationQuery.PageSize,
            TotalCount = totalCount
        };
    }
}
