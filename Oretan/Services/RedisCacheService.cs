using StackExchange.Redis;

namespace Oretan.Services;

public class RedisCacheService : ICacheService
{
    private readonly IConnectionMultiplexer? _redis;
    private readonly IDatabase? _db;

    public RedisCacheService(IConnectionMultiplexer? redis = null)
    {
        _redis = redis;
        _db = _redis?.GetDatabase();
    }

    public async Task<string?> GetAsync(string key)
    {
        if (_db == null) return null;
        
        var value = await _db.StringGetAsync(key);
        return value.HasValue ? value.ToString() : null;
    }

    public async Task SetAsync(string key, string value, TimeSpan? expiry = null)
    {
        if (_db == null) return;
        
        await _db.StringSetAsync(key, value, expiry);
    }

    public async Task RemoveAsync(string key)
    {
        if (_db == null) return;
        
        await _db.KeyDeleteAsync(key);
    }
}
