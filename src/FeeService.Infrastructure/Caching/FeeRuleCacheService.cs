using FeeService.Domain.Aggregates;
using StackExchange.Redis;
using System.Text.Json;

namespace FeeService.Infrastructure.Caching;

public interface IFeeRuleCacheService
{
    Task<List<FeeRule>?> GetActiveRulesAsync();
    Task SetActiveRulesAsync(List<FeeRule> rules, TimeSpan? expiry = null);
    Task InvalidateCacheAsync();
}

public class FeeRuleCacheService : IFeeRuleCacheService
{
    private readonly IConnectionMultiplexer _redis;
    private const string CacheKey = "fee_rules:active";
    private readonly TimeSpan _defaultExpiry = TimeSpan.FromMinutes(5);

    public FeeRuleCacheService(IConnectionMultiplexer redis)
    {
        _redis = redis;
    }

    public async Task<List<FeeRule>?> GetActiveRulesAsync()
    {
        var db = _redis.GetDatabase();
        var cached = await db.StringGetAsync(CacheKey);

        if (cached.IsNullOrEmpty)
            return null;

        return JsonSerializer.Deserialize<List<FeeRule>>(cached!);
    }

    public async Task SetActiveRulesAsync(List<FeeRule> rules, TimeSpan? expiry = null)
    {
        var db = _redis.GetDatabase();
        var serialized = JsonSerializer.Serialize(rules);
        await db.StringSetAsync(CacheKey, serialized, expiry ?? _defaultExpiry);
    }

    public async Task InvalidateCacheAsync()
    {
        var db = _redis.GetDatabase();
        await db.KeyDeleteAsync(CacheKey);
    }
}
