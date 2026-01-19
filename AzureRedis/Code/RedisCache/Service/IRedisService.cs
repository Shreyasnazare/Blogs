namespace RedisCache.Service
{
    public interface IRedisService
    {
        Task<bool> SetAsync(string key, string value, TimeSpan? expiry = null);

        Task<string> GetAsync(string key);
    }
}
