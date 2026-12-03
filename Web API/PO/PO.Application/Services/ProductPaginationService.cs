using PO.Application.Contracts;
using PO.Models;

namespace PO.Application.Services;

public class ProductPaginationService
{
    private readonly IProductRepository _productRepository;

    public ProductPaginationService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<PagedResult<Product>> GetPagedAsync(PaginationQuery query)
    {
        return await _productRepository.GetPagedAsync(query);
    }
}
