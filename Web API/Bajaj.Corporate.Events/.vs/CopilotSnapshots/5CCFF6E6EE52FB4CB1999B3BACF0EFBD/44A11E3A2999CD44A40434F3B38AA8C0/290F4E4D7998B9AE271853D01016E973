using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Contracts;

public interface ICommonRepository
{
    Task<List<TEntity>> GetAllAsync<TEntity>() where TEntity : class;
    Task<TEntity?> GetDetailsAsync<TEntity>(int id) where TEntity : class;
    Task<int> AddAsync<TEntity>(TEntity entity) where TEntity : class;
    Task<int> UpdateAsync<TEntity>(TEntity entity) where TEntity : class;
    Task<int> DeleteAsync<TEntity>(int id) where TEntity : class;

    Task<List<Employee>> GetEmployeesByOrganizationIdAsync(int organizationId);
    Task<List<Employee>> GetEmployeesByDepartmentIdAsync(int departmentId);
    Task<Employee?> GetEmployeeByUserIdAsync(int userId);
    Task<List<Department>> GetDepartmentsByOrganizationIdAsync(int organizationId);
    Task<List<EventCategory>> GetEventCategoriesByOrganizationIdAsync(int organizationId);
    Task<List<EventFeedback>> GetEventFeedbackByEventIdAsync(int eventId);
    Task<List<EventFeedback>> GetEventFeedbackByEmployeeIdAsync(int employeeId);
    Task<List<EventRegistration>> GetEventRegistrationsByEventIdAsync(int eventId);
    Task<List<EventRegistration>> GetEventRegistrationsByEmployeeIdAsync(int employeeId);
    Task<int> GetActiveRegistrationCountAsync(int eventId);
    Task<bool> IsEmployeeRegisteredAsync(int eventId, int employeeId);
    Task<List<Event>> GetEventsByOrganizationIdAsync(int organizationId);
    Task<List<Event>> GetEventsByCategoryIdAsync(int categoryId);
    Task<List<Event>> GetEventsByVenueIdAsync(int venueId);
    Task<List<Event>> GetEventsByOrganizerIdAsync(int organizerId);
    Task<bool> HasVenueConflictAsync(int venueId, DateTime startDateTime, DateTime endDateTime, int? excludeEventId = null);
    Task<List<EventSession>> GetEventSessionsByEventIdAsync(int eventId);
    Task<Organization?> GetOrganizationByDomainAsync(string domain);
    Task<List<Venue>> GetVenuesByOrganizationIdAsync(int organizationId);
}
