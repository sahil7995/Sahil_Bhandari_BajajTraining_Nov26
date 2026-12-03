using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Bajaj.Corporate.Events.Application
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddServiceRegistrations(this IServiceCollection services)
        {
            services.AddScoped<UsersService>();
            services.AddScoped<RolesService>();

            // Entity Services
            services.AddScoped<OrganizationsService>();
            services.AddScoped<DepartmentsService>();
            services.AddScoped<EmployeesService>();
            services.AddScoped<EventCategoriesService>();
            services.AddScoped<VenuesService>();
            services.AddScoped<EventsService>();
            services.AddScoped<EventSessionsService>();
            services.AddScoped<EventRegistrationsService>();
            services.AddScoped<EventFeedbacksService>();

            //Security(authentication)
            services.AddScoped<SecurityService>();
             //Jwt (Authorization)
            services.AddScoped<ITokenGenerator, TokenGeneratorService>();
            return services;
        }
    }
}
