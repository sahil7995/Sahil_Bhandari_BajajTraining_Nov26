using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Services;

public class EmployeesService(ICommonRepository commonRepository)
{
    public async Task<List<Employee>> GetAllEmployeesAsync()
    {
        return await commonRepository.GetAllAsync<Employee>();
    }

    public async Task<Employee?> GetEmployeeDetailsAsync(int id)
    {
        return await commonRepository.GetDetailsAsync<Employee>(id);
    }

    public async Task<List<Employee>> GetEmployeesByOrganizationAsync(int organizationId)
    {
        return await commonRepository.GetEmployeesByOrganizationIdAsync(organizationId);
    }

    public async Task<List<Employee>> GetEmployeesByDepartmentAsync(int departmentId)
    {
        return await commonRepository.GetEmployeesByDepartmentIdAsync(departmentId);
    }

    public async Task<Employee?> GetEmployeeByUserIdAsync(int userId)
    {
        return await commonRepository.GetEmployeeByUserIdAsync(userId);
    }

    public async Task<int> RegisterNewEmployeeAsync(Employee employee)
    {
        if (!await ValidateRelationsAsync(employee))
        {
            return 0;
        }
        return await commonRepository.AddAsync(employee);
    }

    public async Task<int> ModifyEmployeeAsync(Employee employee)
    {
        if (!await ValidateRelationsAsync(employee))
        {
            return 0;
        }
        return await commonRepository.UpdateAsync(employee);
    }

    public async Task<int> RemoveEmployeeAsync(int id)
    {
        return await commonRepository.DeleteAsync<Employee>(id);
    }

    private async Task<bool> ValidateRelationsAsync(Employee employee)
    {
        var organization = await commonRepository.GetDetailsAsync<Organization>(employee.OrganizationId);
        var department = await commonRepository.GetDetailsAsync<Department>(employee.DepartmentId);
        var user = await commonRepository.GetDetailsAsync<User>(employee.UserId);

        if (organization == null || department == null || user == null)
        {
            return false;
        }

        return department.OrganizationId == employee.OrganizationId;
    }
}
