using PO.Application.Contracts;
using PO.Models;

namespace PO.Application.Services;

public class CustomerPaginationService
{
    private readonly ICustomerRepository _customerRepository;

    public CustomerPaginationService(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<PagedResult<Customer>> GetPagedAsync(PaginationQuery query)
    {
        return await _customerRepository.GetPagedAsync(query);
    }
}
