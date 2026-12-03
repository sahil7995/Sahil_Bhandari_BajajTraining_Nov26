using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Services;

public class EventFeedbacksService(ICommonRepository commonRepository)
{
    public async Task<List<EventFeedback>> GetAllFeedbacksAsync()
    {
        return await commonRepository.GetAllAsync<EventFeedback>();
    }

    public async Task<EventFeedback?> GetFeedbackDetailsAsync(int id)
    {
        return await commonRepository.GetDetailsAsync<EventFeedback>(id);
    }

    public async Task<List<EventFeedback>> GetFeedbacksByEventAsync(int eventId)
    {
        return await commonRepository.GetEventFeedbackByEventIdAsync(eventId);
    }

    public async Task<List<EventFeedback>> GetFeedbacksByEmployeeAsync(int employeeId)
    {
        return await commonRepository.GetEventFeedbackByEmployeeIdAsync(employeeId);
    }

    public async Task<int> RegisterNewFeedbackAsync(EventFeedback feedback)
    {
        var ev = await commonRepository.GetDetailsAsync<Event>(feedback.EventId);
        var employee = await commonRepository.GetDetailsAsync<Employee>(feedback.EmployeeId);

        if (ev == null || employee == null)
        {
            return 0;
        }

        feedback.SubmittedAt = DateTime.UtcNow;
        return await commonRepository.AddAsync(feedback);
    }

    public async Task<int> ModifyFeedbackAsync(EventFeedback feedback)
    {
        var ev = await commonRepository.GetDetailsAsync<Event>(feedback.EventId);
        var employee = await commonRepository.GetDetailsAsync<Employee>(feedback.EmployeeId);

        if (ev == null || employee == null)
        {
            return 0;
        }

        return await commonRepository.UpdateAsync(feedback);
    }

    public async Task<int> RemoveFeedbackAsync(int id)
    {
        return await commonRepository.DeleteAsync<EventFeedback>(id);
    }
}
