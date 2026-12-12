using System.Net;
using Microsoft.Extensions.Options;
using PaintCatalogue_WebAPI.Utils;
using PaintCatalogue_WebAPI.Options;
using PaintCatalogue_WebAPI.Extensions;


namespace PaintCatalogue_WebAPI.Middleware;

public class CatalogueAccessMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IOptionsMonitor<CatalogueAccessOptions> _accessOptions;
    private readonly ILogger<CatalogueAccessMiddleware> _logger;

    public CatalogueAccessMiddleware(
        RequestDelegate next,
        IOptionsMonitor<CatalogueAccessOptions> accessOptions,
        ILogger<CatalogueAccessMiddleware> logger)
    {
        _next = next;
        _accessOptions = accessOptions;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var currentMode = _accessOptions.CurrentValue.Mode;

        if (currentMode == AccessMode.Viewer && !IsReadOnlyMethod(context.Request.Method))
        {
            var path = context.Request.Path.Value ?? "/";
            _logger.LogWriteOperationBlocked(context.Request.Method, path);

            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsJsonAsync(
                new { Error = ErrorMessages.ReadOnlyModeEnabled },
                context.RequestAborted);
            return;
        }

        await _next(context);
    }

    private static bool IsReadOnlyMethod(string method) => HttpMethods.IsGet(method) || 
                                                           HttpMethods.IsHead(method) ||
                                                           HttpMethods.IsOptions(method) ||
                                                           HttpMethods.IsTrace(method);
}
