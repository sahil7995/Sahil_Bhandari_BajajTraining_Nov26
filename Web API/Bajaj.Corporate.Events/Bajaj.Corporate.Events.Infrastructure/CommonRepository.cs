using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Dal;
using Bajaj.Corporate.Events.Domain;
using Microsoft.EntityFrameworkCore;

namespace Bajaj.Corporate.Events.Infrastructure;

public class CommonRepository(BajaCorporateDbContext dbContext) : ICommonRepository
{
    public async Task<List<TEntity>> GetAllAsync<TEntity>() where TEntity : class
    {
        return await dbContext.Set<TEntity>().ToListAsync();
    }

    public async Task<TEntity?> GetDetailsAsync<TEntity>(int id) where TEntity : class
    {
        return await dbContext.Set<TEntity>().FindAsync(id);
    }

    public async Task<int> AddAsync<TEntity>(TEntity entity) where TEntity : class
    {
        await dbContext.Set<TEntity>().AddAsync(entity);
        return await dbContext.SaveChangesAsync();
    }

    public async Task<int> UpdateAsync<TEntity>(TEntity entity) where TEntity : class
    {
        dbContext.Entry(entity).State = EntityState.Modified;
        return await dbContext.SaveChangesAsync();
    }

    public async Task<int> DeleteAsync<TEntity>(int id) where TEntity : class
    {
        var entity = await dbContext.Set<TEntity>().FindAsync(id);
        if (entity == null)
        {
            return 0;
        }

        dbContext.Set<TEntity>().Remove(entity);
        return await dbContext.SaveChangesAsync();
    }

    public async Task<List<Employee>> GetEmployeesByOrganizationIdAsync(int organizationId)
    {
        return await dbContext.Employees.AsNoTracking()
            .Where(employee => employee.OrganizationId == organizationId)
            .ToListAsync();
    }

    public async Task<List<Employee>> GetEmployeesByDepartmentIdAsync(int departmentId)
    {
        return await dbContext.Employees.AsNoTracking()
            .Where(employee => employee.DepartmentId == departmentId)
            .ToListAsync();
    }

    public async Task<Employee?> GetEmployeeByUserIdAsync(int userId)
    {
        return await dbContext.Employees.AsNoTracking()
            .FirstOrDefaultAsync(employee => employee.UserId == userId);
    }

    public async Task<List<Department>> GetDepartmentsByOrganizationIdAsync(int organizationId)
    {
        return await dbContext.Departments.AsNoTracking()
            .Where(department => department.OrganizationId == organizationId)
            .ToListAsync();
    }

    public async Task<List<EventCategory>> GetEventCategoriesByOrganizationIdAsync(int organizationId)
    {
        return await dbContext.EventCategories.AsNoTracking()
            .Where(category => category.OrganizationId == organizationId)
            .ToListAsync();
    }

    public async Task<List<EventFeedback>> GetEventFeedbackByEventIdAsync(int eventId)
    {
        return await dbContext.EventFeedbacks.AsNoTracking()
            .Where(feedback => feedback.EventId == eventId)
            .ToListAsync();
    }

    public async Task<List<EventFeedback>> GetEventFeedbackByEmployeeIdAsync(int employeeId)
    {
        return await dbContext.EventFeedbacks.AsNoTracking()
            .Where(feedback => feedback.EmployeeId == employeeId)
            .ToListAsync();
    }

    public async Task<List<EventRegistration>> GetEventRegistrationsByEventIdAsync(int eventId)
    {
        return await dbContext.EventRegistrations.AsNoTracking()
            .Where(registration => registration.EventId == eventId)
            .ToListAsync();
    }

    public async Task<List<EventRegistration>> GetEventRegistrationsByEmployeeIdAsync(int employeeId)
    {
        return await dbContext.EventRegistrations.AsNoTracking()
            .Where(registration => registration.EmployeeId == employeeId)
            .ToListAsync();
    }

    public async Task<int> GetActiveRegistrationCountAsync(int eventId)
    {
        return await dbContext.EventRegistrations.AsNoTracking()
            .CountAsync(registration => registration.EventId == eventId && registration.Status == RegistrationStatus.Registered);
    }

    public async Task<bool> IsEmployeeRegisteredAsync(int eventId, int employeeId)
    {
        return await dbContext.EventRegistrations.AsNoTracking()
            .AnyAsync(registration => registration.EventId == eventId &&
                                      registration.EmployeeId == employeeId &&
                                      registration.Status != RegistrationStatus.Cancelled);
    }

    public async Task<List<Event>> GetEventsByOrganizationIdAsync(int organizationId)
    {
        return await dbContext.Events.AsNoTracking()
            .Where(ev => ev.OrganizationId == organizationId)
            .ToListAsync();
    }

    public async Task<List<Event>> GetEventsByCategoryIdAsync(int categoryId)
    {
        return await dbContext.Events.AsNoTracking()
            .Where(ev => ev.CategoryId == categoryId)
            .ToListAsync();
    }

    public async Task<List<Event>> GetEventsByVenueIdAsync(int venueId)
    {
        return await dbContext.Events.AsNoTracking()
            .Where(ev => ev.VenueId == venueId)
            .ToListAsync();
    }

    public async Task<List<Event>> GetEventsByOrganizerIdAsync(int organizerId)
    {
        return await dbContext.Events.AsNoTracking()
            .Where(ev => ev.OrganizerId == organizerId)
            .ToListAsync();
    }

    public async Task<bool> HasVenueConflictAsync(int venueId, DateTime startDateTime, DateTime endDateTime, int? excludeEventId = null)
    {
        return await dbContext.Events.AsNoTracking()
            .AnyAsync(ev => ev.VenueId == venueId &&
                            ev.Status != EventStatus.Cancelled &&
                            (!excludeEventId.HasValue || ev.Id != excludeEventId.Value) &&
                            ev.StartDateTime < endDateTime &&
                            ev.EndDateTime > startDateTime);
    }

    public async Task<List<EventSession>> GetEventSessionsByEventIdAsync(int eventId)
    {
        return await dbContext.EventSessions.AsNoTracking()
            .Where(session => session.EventId == eventId)
            .OrderBy(session => session.StartTime)
            .ToListAsync();
    }

    public async Task<Organization?> GetOrganizationByDomainAsync(string domain)
    {
        return await dbContext.Organizations.AsNoTracking()
            .FirstOrDefaultAsync(organization => organization.Domain == domain);
    }

    public async Task<List<Venue>> GetVenuesByOrganizationIdAsync(int organizationId)
    {
        return await dbContext.Venues.AsNoTracking()
            .Where(venue => venue.OrganizationId == organizationId)
            .ToListAsync();
    }
}
