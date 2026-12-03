using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Services;

public class DepartmentsService(ICommonRepository commonRepository)
{
    public async Task<List<Department>> GetAllDepartmentsAsync()
    {
        return await commonRepository.GetAllAsync<Department>();
    }

    public async Task<Department?> GetDepartmentDetailsAsync(int id)
    {
        return await commonRepository.GetDetailsAsync<Department>(id);
    }

    public async Task<List<Department>> GetDepartmentsByOrganizationAsync(int organizationId)
    {
        return await commonRepository.GetDepartmentsByOrganizationIdAsync(organizationId);
    }

    public async Task<int> RegisterNewDepartmentAsync(Department department)
    {
        var organization = await commonRepository.GetDetailsAsync<Organization>(department.OrganizationId);
        if (organization == null)
        {
            return 0;
        }
        return await commonRepository.AddAsync(department);
    }

    public async Task<int> ModifyDepartmentAsync(Department department)
    {
        var organization = await commonRepository.GetDetailsAsync<Organization>(department.OrganizationId);
        if (organization == null)
        {
            return 0;
        }
        return await commonRepository.UpdateAsync(department);
    }

    public async Task<int> RemoveDepartmentAsync(int id)
    {
        return await commonRepository.DeleteAsync<Department>(id);
    }
}
