using Microsoft.Extensions.DependencyInjection;
using PO.Application.Services;

namespace PO.Application;

public static class ServiceExtensions
{
    public static IServiceCollection AddServiceRegistrations(this IServiceCollection services)
    {
        services.AddScoped<CustomersService>();
        services.AddScoped<CategoriesService>();
        services.AddScoped<ProductsService>();
        services.AddScoped<OrdersService>();
        services.AddScoped<OrderDetailsService>();
        services.AddScoped<SellersService>();
        services.AddScoped<SuppliersService>();

        services.AddScoped<CustomerPaginationService>();
        services.AddScoped<CategoryPaginationService>();
        services.AddScoped<ProductPaginationService>();

        return services;
    }
}