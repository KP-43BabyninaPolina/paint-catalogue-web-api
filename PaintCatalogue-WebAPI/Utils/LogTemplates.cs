namespace PaintCatalogue_WebAPI.Utils;

public static class LogTemplates
{
    public const string CacheHit = "Cache hit: {CacheKey}";
    public const string CacheMiss = "Cache miss: {CacheKey}";
    public const string CacheInvalidated = "Cache invalidated: {CacheKey}";
    public const string CacheInvalidatedForEntity = "Cache invalidated for {EntityName} {EntityId}";

    public const string EntityCreated = "Created {EntityName} {EntityId}";
    public const string EntityUpdated = "Updated {EntityName} {EntityId}";
    public const string EntityDeleted = "Deleted {EntityName} {EntityId}";
    public const string EntitiesDeletedAll = "Deleted all {EntityName} records ({Count} items)";

    public const string EntityNotFound = "{EntityName} {EntityId} not found";
    public const string BusinessConflict = "Business conflict for {EntityName} {EntityId}: {Reason}";
    public const string BusinessConflictGlobal = "Business conflict: {Reason}";
    
    public const string WriteOperationBlocked =
        "Blocked {HttpMethod} request to {RequestPath}: API is running in Viewer mode";
}