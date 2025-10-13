using StackExchange.Redis;

namespace LeaveService.Business
{
    public class RedisCacheService : IRedisCacheService
    {
        private readonly IDatabase _db;

        public RedisCacheService(IConnectionMultiplexer connection)
        {
            _db = connection.GetDatabase();
        }

        public async Task SetAsync(string key, string value, TimeSpan? expiry = null)
        {
            try
            {
                await _db.StringSetAsync(key, value, expiry);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Redis SetAsync Error: {ex.Message}");
            }
        }

        public async Task<string?> GetAsync(string key)
        {
            try
            {
                var result = await _db.StringGetAsync(key);
                return result.HasValue ? result.ToString() : null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Redis GetAsync Error: {ex.Message}");
                return null;
            }
        }

        public async Task RemoveAsync(string key)
        {
            try
            {
                await _db.KeyDeleteAsync(key);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Redis RemoveAsync Error: {ex.Message}");
            }
        }

        public async Task RemovePatternAsync(string pattern)
        {
            try
            {
                var server = _db.Multiplexer.GetServer(_db.Multiplexer.GetEndPoints().First());
                var keys = server.Keys(pattern: pattern);
                
                foreach (var key in keys)
                {
                    await _db.KeyDeleteAsync(key);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Redis RemovePatternAsync Error: {ex.Message}");
            }
        }
    }
}