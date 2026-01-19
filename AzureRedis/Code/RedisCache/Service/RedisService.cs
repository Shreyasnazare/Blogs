using Microsoft.Extensions.Options;
using RedisCache.Model;
using StackExchange.Redis;
using System.Net;
using System.Text.Json;
namespace RedisCache.Service
{
    public class RedisService : IRedisService
    {
        private readonly IDatabase _database;
        public RedisService(IOptions<RedisSettings> options) {

            System.Net.ServicePointManager.SecurityProtocol =
        System.Net.SecurityProtocolType.Tls12;


             // Note : the conenction to port 6380 cannot be made if newtork blocks it (unable to make connectino with this code )
             // not a code issue but some netwok issue itself
            string connectionString = options.Value.ConnectionString;
            var connection = ConnectionMultiplexer.Connect(
            options.Value.ConnectionString);
            _database = connection.GetDatabase();

            Console.WriteLine("Redis connected: " + connection.IsConnected);

            //var host = "azureredis16Jan2026.redis.cache.windows.net";
            //var ipv4 = Dns.GetHostAddresses(host)
            //              .First(ip => ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork);

            //var config = new ConfigurationOptions
            //{
            //    Password = options.Value.ConnectionString
            //        .Split("password=")[1]
            //        .Split(',')[0],
            //    Ssl = true,
            //    AbortOnConnectFail = false,
            //    ConnectTimeout = 20000,
            //    SyncTimeout = 20000
            //};

            //config.EndPoints.Add(ipv4, 6380);

            //var connection = ConnectionMultiplexer.Connect(config);



            //Console.WriteLine(connection.IsConnected);

        }
        public async Task<bool> SetAsync(string key, string value, TimeSpan? expiry = null)
        {
            var json = JsonSerializer.Serialize(value);
            return await _database.StringSetAsync(key, json, (Expiration)expiry);
        }

        public async Task<string> GetAsync(string key)
        {
            var value = await _database.StringGetAsync(key);

            if (!value.HasValue)
                return "";

            return value;
        }
    }
}
