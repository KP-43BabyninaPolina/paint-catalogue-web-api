using PaintCatalogue_WebAPI.Utils;

namespace PaintCatalogue_WebAPI.Extensions;

public static partial class LoggerExtensions
{
    // Caching
    [LoggerMessage(EventId = 1001, Level = LogLevel.Information, Message = LogTemplates.CacheHit)]
    public static partial void LogCacheHit(this ILogger logger, string cacheKey);

    [LoggerMessage(EventId = 1002, Level = LogLevel.Information, Message = LogTemplates.CacheMiss)]
    public static partial void LogCacheMiss(this ILogger logger, string cacheKey);

    [LoggerMessage(EventId = 1003, Level = LogLevel.Information, Message = LogTemplates.CacheInvalidated)]
    public static partial void LogCacheInvalidated(this ILogger logger, string cacheKey);

    [LoggerMessage(EventId = 1004, Level = LogLevel.Information, Message = LogTemplates.CacheInvalidatedForEntity)]
    public static partial void LogCacheInvalidatedForEntity(this ILogger logger, string entityName, int entityId);

    // CRUD operations
    [LoggerMessage(EventId = 2001, Level = LogLevel.Information, Message = LogTemplates.EntityCreated)]
    public static partial void LogEntityCreated(this ILogger logger, string entityName, int entityId);

    [LoggerMessage(EventId = 2002, Level = LogLevel.Information, Message = LogTemplates.EntityUpdated)]
    public static partial void LogEntityUpdated(this ILogger logger, string entityName, int entityId);

    [LoggerMessage(EventId = 2003, Level = LogLevel.Information, Message = LogTemplates.EntityDeleted)]
    public static partial void LogEntityDeleted(this ILogger logger, string entityName, int entityId);

    [LoggerMessage(EventId = 2004, Level = LogLevel.Information, Message = LogTemplates.EntitiesDeletedAll)]
    public static partial void LogEntitiesDeletedAll(this ILogger logger, string entityName, int count);

    // Warnings and conflicts
    [LoggerMessage(EventId = 3001, Level = LogLevel.Warning, Message = LogTemplates.EntityNotFound)]
    public static partial void LogEntityNotFound(this ILogger logger, string entityName, int entityId);

    [LoggerMessage(EventId = 3002, Level = LogLevel.Warning, Message = LogTemplates.BusinessConflict)]
    public static partial void LogBusinessConflict(this ILogger logger, string entityName, int entityId, string reason);

    [LoggerMessage(EventId = 3003, Level = LogLevel.Warning, Message = LogTemplates.BusinessConflictGlobal)]
    public static partial void LogBusinessConflictGlobal(this ILogger logger, string reason);
    
    [LoggerMessage(EventId = 3004, Level = LogLevel.Warning, Message = LogTemplates.WriteOperationBlocked)]
    public static partial void LogWriteOperationBlocked(this ILogger logger, string httpMethod, string requestPath);
}