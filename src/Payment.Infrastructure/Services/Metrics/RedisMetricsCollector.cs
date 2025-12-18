using Payment.Domain.Interfaces;
using StackExchange.Redis;

namespace Payment.Infrastructure.Services.Metrics;

public class RedisMetricsCollector : IMetricsCollector
{
    private readonly IConnectionMultiplexer _redis;
    private const int WindowMinutes = 5;

    public RedisMetricsCollector(IConnectionMultiplexer redis)
    {
        _redis = redis;
    }

    public async Task RecordTransactionAsync(string connectorCode, bool isSuccess, long durationMs)
    {
        var db = _redis.GetDatabase();
        var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmm");
        var type = isSuccess ? "success" : "fail";
        var key = $"metrics:{connectorCode}:{type}:{timestamp}";
        
        // Latency Bucket
        string bucket;
        if (durationMs < 100) bucket = "0-100";
        else if (durationMs < 500) bucket = "100-500";
        else if (durationMs < 1000) bucket = "500-1000";
        else bucket = "1000+";

        var latencyKey = $"metrics:{connectorCode}:latency:{bucket}:{timestamp}";

        // Pipeline keys
        var batch = db.CreateBatch();
        var task1 = batch.StringIncrementAsync(key);
        var task2 = batch.KeyExpireAsync(key, TimeSpan.FromMinutes(10)); // Keep for 10 mins
        
        var task3 = batch.StringIncrementAsync(latencyKey);
        var task4 = batch.KeyExpireAsync(latencyKey, TimeSpan.FromMinutes(10));

        batch.Execute();

        await Task.WhenAll(task1, task2, task3, task4);
    }

    public async Task<ConnectorHealth> GetHealthAsync(string connectorCode)
    {
        var db = _redis.GetDatabase();
        var now = DateTime.UtcNow;
        var keys = new List<RedisKey>();

        for (int i = 0; i < WindowMinutes; i++)
        {
            var timestamp = now.AddMinutes(-i).ToString("yyyyMMddHHmm");
            keys.Add($"metrics:{connectorCode}:success:{timestamp}");
            keys.Add($"metrics:{connectorCode}:fail:{timestamp}");
        }

        var values = await db.StringGetAsync(keys.ToArray());
        
        long successes = 0;
        long failures = 0;

        for (int i = 0; i < values.Length; i += 2)
        {
            successes += (long)(values[i].HasValue ? values[i] : 0);
            failures += (long)(values[i+1].HasValue ? values[i+1] : 0);
        }

        var total = successes + failures;
        if (total == 0) return new ConnectorHealth(1.0, 0); // Assume healthy if no data

        return new ConnectorHealth((double)successes / total, total);
    }

    public async Task<Dictionary<string, long>> GetLatencyDistributionAsync(string connectorCode)
    {
        var db = _redis.GetDatabase();
        var now = DateTime.UtcNow;
        var buckets = new[] { "0-100", "100-500", "500-1000", "1000+" };
        var result = new Dictionary<string, long>();

        foreach (var bucket in buckets)
        {
            var keys = new List<RedisKey>();
            for (int i = 0; i < WindowMinutes; i++)
            {
                var timestamp = now.AddMinutes(-i).ToString("yyyyMMddHHmm");
                keys.Add($"metrics:{connectorCode}:latency:{bucket}:{timestamp}");
            }

            var values = await db.StringGetAsync(keys.ToArray());
            long count = 0;
            foreach (var val in values)
            {
                if (val.HasValue) count += (long)val;
            }
            result[bucket] = count;
        }

        return result;
    }
}
