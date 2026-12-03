using PO.Models;

namespace PO.Application.Contracts;

public interface IPagedRepository<T> where T : class
{
    Task<PagedResult<T>> GetPagedAsync(PaginationQuery query);
}
