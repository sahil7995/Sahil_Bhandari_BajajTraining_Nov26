using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Services;

public class VenuesService(ICommonRepository commonRepository)
{
    public async Task<List<Venue>> GetAllVenuesAsync()
    {
        return await commonRepository.GetAllAsync<Venue>();
    }

    public async Task<Venue?> GetVenueDetailsAsync(int id)
    {
        return await commonRepository.GetDetailsAsync<Venue>(id);
    }

    public async Task<List<Venue>> GetVenuesByOrganizationAsync(int organizationId)
    {
        return await commonRepository.GetVenuesByOrganizationIdAsync(organizationId);
    }

    public async Task<int> RegisterNewVenueAsync(Venue venue)
    {
        var organization = await commonRepository.GetDetailsAsync<Organization>(venue.OrganizationId);
        if (organization == null)
        {
            return 0;
        }
        return await commonRepository.AddAsync(venue);
    }

    public async Task<int> ModifyVenueAsync(Venue venue)
    {
        var organization = await commonRepository.GetDetailsAsync<Organization>(venue.OrganizationId);
        if (organization == null)
        {
            return 0;
        }
        return await commonRepository.UpdateAsync(venue);
    }

    public async Task<int> RemoveVenueAsync(int id)
    {
        return await commonRepository.DeleteAsync<Venue>(id);
    }
}
