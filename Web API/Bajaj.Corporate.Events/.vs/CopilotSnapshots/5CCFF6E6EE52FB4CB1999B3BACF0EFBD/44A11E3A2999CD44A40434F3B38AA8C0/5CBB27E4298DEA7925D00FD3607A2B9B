using Bajaj.Corporate.Events.Application.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace Bajaj.Corporate.Events.Infrastructure;

public static class InfrastructureExtensions
{
    public static IServiceCollection AddRepositoryRegistrations(this IServiceCollection services)
    {
        services.AddScoped<ICommonRepository, CommonRepository>();
        services.AddScoped<ISecurityRepository, SecurityRepository>();
        return services;
    }
}
