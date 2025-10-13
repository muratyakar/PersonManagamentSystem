using DeviceDetectorNET;
using MongoDB.Bson;
using MongoDB.Driver;

namespace ApiGatewayService
{
    public class RequestLoggerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IMongoCollection<BsonDocument> _logCollection;

        public RequestLoggerMiddleware(RequestDelegate next, IConfiguration configuration)
        {
            _next = next;


            var connectionString = configuration["MongoSettings:ConnectionString"];
            var mongoClient = new MongoClient(connectionString);
            var mongoDatabase = mongoClient.GetDatabase(configuration["MongoSettings:DatabaseName"]);
            _logCollection = mongoDatabase.GetCollection<BsonDocument>("ApiGatewayLogs");
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var userAgent = context.Request.Headers["User-Agent"].ToString();

            var dd = new DeviceDetector(userAgent);
            dd.Parse();

            string deviceType = dd.IsBot() ? "Bot" : dd.GetDeviceName() ?? "Unknown";

            var clientInfo = dd.GetClient();
            string browser = clientInfo?.Match?.Name ?? "Unknown Browser";
            string browserVersion = clientInfo?.Match?.Version ?? "?";

            var osInfo = dd.GetOs();
            string os = osInfo?.Match?.Name ?? "Unknown OS";
            string osVersion = osInfo?.Match?.Version ?? "?";

            string realIp = context.Request.Headers["X-Forwarded-For"].FirstOrDefault()
                            ?? context.Connection.RemoteIpAddress?.ToString() ?? "Unknown";

            var log = new BsonDocument()
                .Add("IpAddress", realIp)
                .Add("UserAgent", userAgent)
                .Add("Browser", browser)
                .Add("BrowserVersion", browserVersion)
                .Add("DeviceType", deviceType)
                .Add("OS", os)
                .Add("OSVersion", osVersion)
                .Add("Method", context.Request.Method)
                .Add("Path", context.Request.Path.ToString())
                .Add("QueryString", context.Request.QueryString.ToString())
                .Add("Timestamp", DateTime.UtcNow);

            try
            {
                await _logCollection.InsertOneAsync(log);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Gateway logging to Mongo failed: {ex.Message}");
            }

            await _next(context);
        }
    }
}
