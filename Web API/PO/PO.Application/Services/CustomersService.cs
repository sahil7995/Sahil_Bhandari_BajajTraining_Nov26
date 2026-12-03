using PO.Application.Contracts;
using PO.Models;

namespace PO.Application.Services;

public class CustomersService
{
    private readonly ICommonRepository<Customer> _customerRepository;

    public CustomersService(ICommonRepository<Customer> customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<List<Customer>> GetAllAsync()
    {
        return await _customerRepository.GetAllAsync();
    }

    public async Task<Customer?> GetByIdAsync(int id)
    {
        return await _customerRepository.GetByIdAsync(id);
    }

    public async Task<int> AddAsync(Customer customer)
    {
        return await _customerRepository.AddAsync(customer);
    }

    public async Task<int> UpdateAsync(Customer customer)
    {
        return await _customerRepository.UpdateAsync(customer);
    }

    public async Task<int> DeleteAsync(int id)
    {
        return await _customerRepository.DeleteAsync(id);
    }
}