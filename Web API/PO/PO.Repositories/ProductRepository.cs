using Microsoft.EntityFrameworkCore;
using PO.Application.Contracts;
using PO.Dal;
using PO.Models;

namespace PO.Repositories;

public class ProductRepository : PagedRepositoryBase<Product>, IProductRepository
{
    public ProductRepository(WebApiPoDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<PagedResult<Product>> GetPagedAsync(PaginationQuery query)
    {
        IQueryable<Product> products = _dbContext.Products
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .AsNoTracking();

        bool desc = IsDescending(query.SortOrder);

        products = query.SortBy?.ToLowerInvariant() switch
        {
            "productname" or "name" => desc
                ? products.OrderByDescending(p => p.ProductName)
                : products.OrderBy(p => p.ProductName),
            "unitprice" or "price" => desc
                ? products.OrderByDescending(p => p.UnitPrice)
                : products.OrderBy(p => p.UnitPrice),
            "stockquantity" or "stock" => desc
                ? products.OrderByDescending(p => p.StockQuantity)
                : products.OrderBy(p => p.StockQuantity),
            "categoryid" => desc
                ? products.OrderByDescending(p => p.CategoryId)
                : products.OrderBy(p => p.CategoryId),
            "supplierid" => desc
                ? products.OrderByDescending(p => p.SupplierId)
                : products.OrderBy(p => p.SupplierId),
            _ => desc
                ? products.OrderByDescending(p => p.ProductId)
                : products.OrderBy(p => p.ProductId)
        };

        return await ToPagedResultAsync(products, query);
    }
}
