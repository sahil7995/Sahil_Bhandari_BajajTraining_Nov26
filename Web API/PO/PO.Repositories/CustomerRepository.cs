using Microsoft.EntityFrameworkCore;
using PO.Application.Contracts;
using PO.Dal;
using PO.Models;

namespace PO.Repositories;

public class CustomerRepository : PagedRepositoryBase<Customer>, ICustomerRepository
{
    public CustomerRepository(WebApiPoDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<PagedResult<Customer>> GetPagedAsync(PaginationQuery query)
    {
        IQueryable<Customer> customers = _dbContext.Customers.AsNoTracking();
        bool desc = IsDescending(query.SortOrder);

        customers = query.SortBy?.ToLowerInvariant() switch
        {
            "contactname" or "name" => desc
                ? customers.OrderByDescending(c => c.ContactName)
                : customers.OrderBy(c => c.ContactName),
            "city" => desc
                ? customers.OrderByDescending(c => c.City)
                : customers.OrderBy(c => c.City),
            "email" => desc
                ? customers.OrderByDescending(c => c.Email)
                : customers.OrderBy(c => c.Email),
            "zipcode" => desc
                ? customers.OrderByDescending(c => c.Zipcode)
                : customers.OrderBy(c => c.Zipcode),
            _ => desc
                ? customers.OrderByDescending(c => c.CustomerId)
                : customers.OrderBy(c => c.CustomerId)
        };

        return await ToPagedResultAsync(customers, query);
    }
}
