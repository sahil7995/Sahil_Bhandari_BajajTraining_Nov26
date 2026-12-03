using eCommerce.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.Design;

namespace eCommerce.Application;

public static class ServiceExtesnions
{
    public static IServiceCollection AddServiceRegistrations(this IServiceCollection services)
    {
        services.AddScoped<ProductsService>();
        services.AddScoped<CategoriesService>();
        services.AddScoped<CartsService>();
        services.AddScoped<CartItemsService>();
        services.AddScoped<CommonQueriesService>();

        return services;
    }

}
