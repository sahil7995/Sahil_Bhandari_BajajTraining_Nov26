using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Services;

public class RolesService(ICommonRepository commonRepository)
{
    public async Task<List<Role>> GetAllRolesAsync()
    {
        return await commonRepository.GetAllAsync<Role>();
    }

    public async Task<Role?> GetRoleDetailsAsync(int id)
    {
        return await commonRepository.GetDetailsAsync<Role>(id);
    }

    public async Task<int> RegisterNewRoleAsync(Role role)
    {
        return await commonRepository.AddAsync(role);
    }

    public async Task<int> ModifyRoleAsync(Role role)
    {
        return await commonRepository.UpdateAsync(role);
    }

    public async Task<int> RemoveRoleAsync(int id)
    {
        return await commonRepository.DeleteAsync<Role>(id);
    }
}
