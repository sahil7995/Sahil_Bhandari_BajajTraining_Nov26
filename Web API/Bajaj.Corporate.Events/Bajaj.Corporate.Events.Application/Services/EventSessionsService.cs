using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Services;

public class EventSessionsService(ICommonRepository commonRepository)
{
    public async Task<List<EventSession>> GetAllSessionsAsync()
    {
        return await commonRepository.GetAllAsync<EventSession>();
    }

    public async Task<EventSession?> GetSessionDetailsAsync(int id)
    {
        return await commonRepository.GetDetailsAsync<EventSession>(id);
    }

    public async Task<List<EventSession>> GetSessionsByEventAsync(int eventId)
    {
        return await commonRepository.GetEventSessionsByEventIdAsync(eventId);
    }

    public async Task<int> RegisterNewSessionAsync(EventSession session)
    {
        if (!await ValidateSessionAsync(session))
        {
            return 0;
        }
        return await commonRepository.AddAsync(session);
    }

    public async Task<int> ModifySessionAsync(EventSession session)
    {
        if (!await ValidateSessionAsync(session))
        {
            return 0;
        }
        return await commonRepository.UpdateAsync(session);
    }

    public async Task<int> RemoveSessionAsync(int id)
    {
        return await commonRepository.DeleteAsync<EventSession>(id);
    }

    private async Task<bool> ValidateSessionAsync(EventSession session)
    {
        if (session.StartTime >= session.EndTime)
        {
            return false;
        }
        var ev = await commonRepository.GetDetailsAsync<Event>(session.EventId);
        return ev != null;
    }
}
