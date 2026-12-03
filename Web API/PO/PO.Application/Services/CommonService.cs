using PO.Application.Contracts;

namespace PO.Application.Services;

public class CommonService<T> where T : class
{
    private readonly ICommonRepository<T> _repository;

    public CommonService(ICommonRepository<T> repository)
    {
        _repository = repository;
    }

    public virtual async Task<List<T>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public virtual async Task<T?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public virtual async Task<int> AddAsync(T entity)
    {
        return await _repository.AddAsync(entity);
    }

    public virtual async Task<int> UpdateAsync(T entity)
    {
        return await _repository.UpdateAsync(entity);
    }

    public virtual async Task<int> DeleteAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }
}
