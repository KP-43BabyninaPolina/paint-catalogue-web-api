using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;

namespace PaintCatalogue_WebAPI.Extensions;

public static class DistributedCacheExtensions
{
    public static async Task<T?> GetRecordAsync<T>(
        this IDistributedCache cache,
        string key,
        CancellationToken cancellationToken = default)
    {
        var bytes = await cache.GetAsync(key, cancellationToken);
        if (bytes is null || bytes.Length == 0)
        {
            return default;
        }

        return JsonSerializer.Deserialize<T>(Encoding.UTF8.GetString(bytes));
    }

    public static Task SetRecordAsync<T>(
        this IDistributedCache cache,
        string key,
        T value,
        DistributedCacheEntryOptions options,
        CancellationToken cancellationToken = default)
    {
        var bytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(value));
        return cache.SetAsync(key, bytes, options, cancellationToken);
    }
}