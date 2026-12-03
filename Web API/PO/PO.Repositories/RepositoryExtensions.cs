using Microsoft.Extensions.DependencyInjection;
using PO.Application.Contracts;
using PO.Models;

namespace PO.Repositories;

public static class RepositoryExtensions
{
    public static IServiceCollection AddRepositoryRegistrations(this IServiceCollection services)
    {
        services.AddScoped<ICommonRepository<Customer>, CommonRepository<Customer>>();
        services.AddScoped<ICommonRepository<Category>, CommonRepository<Category>>();
        services.AddScoped<ICommonRepository<Product>, CommonRepository<Product>>();
        services.AddScoped<ICommonRepository<Order>, CommonRepository<Order>>();
        services.AddScoped<ICommonRepository<OrderDetail>, CommonRepository<OrderDetail>>();
        services.AddScoped<ICommonRepository<Seller>, CommonRepository<Seller>>();
        services.AddScoped<ICommonRepository<Supplier>, CommonRepository<Supplier>>();

        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();

        return services;
    }
}