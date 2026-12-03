using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Services;

public class OrganizationsService(ICommonRepository commonRepository)
{
    public async Task<List<Organization>> GetAllOrganizationsAsync()
    {
        return await commonRepository.GetAllAsync<Organization>();
    }

    public async Task<Organization?> GetOrganizationDetailsAsync(int id)
    {
        return await commonRepository.GetDetailsAsync<Organization>(id);
    }

    public async Task<Organization?> GetOrganizationByDomainAsync(string domain)
    {
        return await commonRepository.GetOrganizationByDomainAsync(domain);
    }

    public async Task<int> RegisterNewOrganizationAsync(Organization organization)
    {
        if (organization.CreatedAt == default)
        {
            organization.CreatedAt = DateTime.UtcNow;
        }
        return await commonRepository.AddAsync(organization);
    }

    public async Task<int> ModifyOrganizationAsync(Organization organization)
    {
        return await commonRepository.UpdateAsync(organization);
    }

    public async Task<int> RemoveOrganizationAsync(int id)
    {
        return await commonRepository.DeleteAsync<Organization>(id);
    }
}
