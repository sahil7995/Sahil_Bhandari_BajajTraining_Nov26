using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Services;

public class EventsService(ICommonRepository commonRepository)
{
    public async Task<List<Event>> GetAllEventsAsync()
    {
        return await commonRepository.GetAllAsync<Event>();
    }

    public async Task<Event?> GetEventDetailsAsync(int id)
    {
        return await commonRepository.GetDetailsAsync<Event>(id);
    }

    public async Task<List<Event>> GetEventsByOrganizationAsync(int organizationId)
    {
        return await commonRepository.GetEventsByOrganizationIdAsync(organizationId);
    }

    public async Task<List<Event>> GetEventsByCategoryAsync(int categoryId)
    {
        return await commonRepository.GetEventsByCategoryIdAsync(categoryId);
    }

    public async Task<List<Event>> GetEventsByVenueAsync(int venueId)
    {
        return await commonRepository.GetEventsByVenueIdAsync(venueId);
    }

    public async Task<List<Event>> GetEventsByOrganizerAsync(int organizerId)
    {
        return await commonRepository.GetEventsByOrganizerIdAsync(organizerId);
    }

    public async Task<int> RegisterNewEventAsync(Event ev)
    {
        if (!await ValidateEventAsync(ev, excludeEventId: null))
        {
            return 0;
        }
        return await commonRepository.AddAsync(ev);
    }

    public async Task<int> ModifyEventAsync(Event ev)
    {
        if (!await ValidateEventAsync(ev, excludeEventId: ev.Id))
        {
            return 0;
        }
        return await commonRepository.UpdateAsync(ev);
    }

    public async Task<int> RemoveEventAsync(int id)
    {
        return await commonRepository.DeleteAsync<Event>(id);
    }

    private async Task<bool> ValidateEventAsync(Event ev, int? excludeEventId)
    {
        if (ev.StartDateTime >= ev.EndDateTime)
        {
            return false;
        }

        var organization = await commonRepository.GetDetailsAsync<Organization>(ev.OrganizationId);
        var category = await commonRepository.GetDetailsAsync<EventCategory>(ev.CategoryId);
        var venue = await commonRepository.GetDetailsAsync<Venue>(ev.VenueId);
        var organizer = await commonRepository.GetDetailsAsync<Employee>(ev.OrganizerId);

        if (organization == null || category == null || venue == null || organizer == null)
        {
            return false;
        }

        if (category.OrganizationId != ev.OrganizationId ||
            venue.OrganizationId != ev.OrganizationId ||
            organizer.OrganizationId != ev.OrganizationId)
        {
            return false;
        }

        if (await commonRepository.HasVenueConflictAsync(ev.VenueId, ev.StartDateTime, ev.EndDateTime, excludeEventId))
        {
            return false;
        }

        return true;
    }
}
