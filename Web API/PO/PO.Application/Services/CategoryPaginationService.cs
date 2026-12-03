using PO.Application.Contracts;
using PO.Models;

namespace PO.Application.Services;

public class CategoryPaginationService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryPaginationService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<PagedResult<Category>> GetPagedAsync(PaginationQuery query)
    {
        return await _categoryRepository.GetPagedAsync(query);
    }
}
