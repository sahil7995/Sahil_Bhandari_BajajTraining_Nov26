using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Services;

public class EventCategoriesService(ICommonRepository commonRepository)
{
    public async Task<List<EventCategory>> GetAllCategoriesAsync()
    {
        return await commonRepository.GetAllAsync<EventCategory>();
    }

    public async Task<EventCategory?> GetCategoryDetailsAsync(int id)
    {
        return await commonRepository.GetDetailsAsync<EventCategory>(id);
    }

    public async Task<List<EventCategory>> GetCategoriesByOrganizationAsync(int organizationId)
    {
        return await commonRepository.GetEventCategoriesByOrganizationIdAsync(organizationId);
    }

    public async Task<int> RegisterNewCategoryAsync(EventCategory category)
    {
        var organization = await commonRepository.GetDetailsAsync<Organization>(category.OrganizationId);
        if (organization == null)
        {
            return 0;
        }
        return await commonRepository.AddAsync(category);
    }

    public async Task<int> ModifyCategoryAsync(EventCategory category)
    {
        var organization = await commonRepository.GetDetailsAsync<Organization>(category.OrganizationId);
        if (organization == null)
        {
            return 0;
        }
        return await commonRepository.UpdateAsync(category);
    }

    public async Task<int> RemoveCategoryAsync(int id)
    {
        return await commonRepository.DeleteAsync<EventCategory>(id);
    }
}
