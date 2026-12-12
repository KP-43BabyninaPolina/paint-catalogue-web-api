using PaintCatalogue_WebAPI.Extensions;
using Serilog;

namespace PaintCatalogue_WebAPI;

public static class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Logging.ClearProviders();
        builder.Host.UseSerilog((context, config) =>
            config.ReadFrom.Configuration(context.Configuration));

        builder.Services.AddControllers();
        builder.Services.AddDistributedMemoryCache();
        builder.Services.AddValidatedOptions();
        builder.Services.AddCataloguePersistence(builder.Configuration);
        builder.Services.AddCatalogueServices();
        builder.Services.AddCatalogueMappingAndValidation();
        builder.Services.AddCatalogueExceptionHandling();
        builder.Services.AddCatalogueOpenApi();
        builder.Services.AddCatalogueCors(builder.Configuration);
        
        var app = builder.Build();

        app.UseExceptionHandler();
        app.UseSerilogRequestLogging();
        app.UseCatalogueOpenApi();
        app.UseCatalogueCors();
        app.UseCatalogueAccessControl();

        app.MapControllers();

        app.Run();
    }
}