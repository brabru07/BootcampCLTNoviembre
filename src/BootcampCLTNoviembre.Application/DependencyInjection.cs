using BootcampCLTNoviembre.Application.Abstractions;
using BootcampCLTNoviembre.Application.Products;
using Microsoft.Extensions.DependencyInjection;

namespace BootcampCLTNoviembre.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        return services;
    }
}
