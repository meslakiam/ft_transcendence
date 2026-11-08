using System.Text.Json;
using Core.Interfaces;
using StackExchange.Redis;

namespace Infrastructure.Services;

public class RedisCacheService(IConnectionMultiplexer redis)
    : ICacheService
{
    private readonly IDatabase database = redis.GetDatabase();

    public async Task<T?> GetAsync<T>(string key)
    {
        var cachedValue = await database.StringGetAsync(key);

        if (cachedValue.IsNull)
            return default;

        return JsonSerializer.Deserialize<T>(cachedValue.ToString());
    }

    public async Task SetAsync<T>(
        string key,
        T value,
        TimeSpan expiration)
    {
        var serializedValue = JsonSerializer.Serialize(value);

        await database.StringSetAsync(
            key,
            serializedValue,
            expiration);
    }

    public Task<long> IncrementAsync(string key)
    {
        return database.StringIncrementAsync(key);
    }
}
