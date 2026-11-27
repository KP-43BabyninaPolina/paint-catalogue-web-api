using PaintCatalogue_WebAPI.Services;
using PaintCatalogue_WebAPI.Services.Contracts;
using PaintCatalogue_WebAPI.Storage;
using PaintCatalogue_WebAPI.Storage.Contracts;

namespace PaintCatalogue_WebAPI.Extensions;

public static class CatalogueServiceCollectionExtensions
{
    public static IServiceCollection AddRepositories(this IServiceCollection services) => services
        .AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>))
        .AddScoped<IPaintRepository, PaintRepository>()
        .AddScoped<IBrandRepository, BrandRepository>();
    
    public static IServiceCollection AddCatalogueServices(this IServiceCollection services)
    {
        services.AddScoped<IBrandService, BrandService>();
        services.AddScoped<IPaintService, PaintService>();

        return services;
    }
}