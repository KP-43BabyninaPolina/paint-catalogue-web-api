using PaintCatalogue_WebAPI.Middleware;

namespace PaintCatalogue_WebAPI.Extensions;

public static class CatalogueMiddlewareExtensions
{
    public static IApplicationBuilder UseCatalogueCors(this IApplicationBuilder app) =>
        app.UseCors(CatalogueServiceCollectionExtensions.FrontendCorsPolicy);
    
    public static IApplicationBuilder UseCatalogueAccessControl(this IApplicationBuilder app) =>
        app.UseMiddleware<CatalogueAccessMiddleware>();
    
    public static WebApplication UseCatalogueOpenApi(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/openapi/v1.json", "v1");
            });
        }

        return app;
    }
}