using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Services;

public class EventRegistrationsService(ICommonRepository commonRepository)
{
    public async Task<List<EventRegistration>> GetAllRegistrationsAsync()
    {
        return await commonRepository.GetAllAsync<EventRegistration>();
    }

    public async Task<EventRegistration?> GetRegistrationDetailsAsync(int id)
    {
        return await commonRepository.GetDetailsAsync<EventRegistration>(id);
    }

    public async Task<List<EventRegistration>> GetRegistrationsByEventAsync(int eventId)
    {
        return await commonRepository.GetEventRegistrationsByEventIdAsync(eventId);
    }

    public async Task<List<EventRegistration>> GetRegistrationsByEmployeeAsync(int employeeId)
    {
        return await commonRepository.GetEventRegistrationsByEmployeeIdAsync(employeeId);
    }

    public async Task<int> RegisterNewRegistrationAsync(EventRegistration registration)
    {
        var ev = await commonRepository.GetDetailsAsync<Event>(registration.EventId);
        var employee = await commonRepository.GetDetailsAsync<Employee>(registration.EmployeeId);

        if (ev == null || employee == null)
        {
            return 0;
        }

        if (ev.Status == EventStatus.Cancelled || ev.Status == EventStatus.Completed)
        {
            return 0;
        }

        if (ev.RegistrationDeadline.HasValue && DateTime.UtcNow > ev.RegistrationDeadline.Value)
        {
            return 0;
        }

        if (await commonRepository.IsEmployeeRegisteredAsync(registration.EventId, registration.EmployeeId))
        {
            return 0;
        }

        if (string.IsNullOrWhiteSpace(registration.QrCodeToken))
        {
            registration.QrCodeToken = Guid.NewGuid().ToString("N");
        }

        registration.RegisteredAt = DateTime.UtcNow;

        if (ev.MaxAttendees.HasValue)
        {
            var activeCount = await commonRepository.GetActiveRegistrationCountAsync(ev.Id);
            registration.Status = activeCount >= ev.MaxAttendees.Value
                ? RegistrationStatus.Waitlisted
                : RegistrationStatus.Registered;
        }
        else
        {
            registration.Status = RegistrationStatus.Registered;
        }

        return await commonRepository.AddAsync(registration);
    }

    public async Task<int> ModifyRegistrationAsync(EventRegistration registration)
    {
        var ev = await commonRepository.GetDetailsAsync<Event>(registration.EventId);
        var employee = await commonRepository.GetDetailsAsync<Employee>(registration.EmployeeId);

        if (ev == null || employee == null)
        {
            return 0;
        }

        return await commonRepository.UpdateAsync(registration);
    }

    public async Task<int> RemoveRegistrationAsync(int id)
    {
        return await commonRepository.DeleteAsync<EventRegistration>(id);
    }
}
