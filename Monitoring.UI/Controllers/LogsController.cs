using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Monitoring.UI.Controllers
{
    public class LogsController : Controller
    {
        private readonly IMongoCollection<BsonDocument> _logCollection;

        public LogsController(IConfiguration config)
        {
            var client = new MongoClient(config["MongoSettings:ConnectionString"]);
            var db = client.GetDatabase(config["MongoSettings:DatabaseName"]);
            _logCollection = db.GetCollection<BsonDocument>("ApiGatewayLogs");
        }

        public IActionResult Index()
        {
            var logs = _logCollection.Find(new BsonDocument())
                .Sort(Builders<BsonDocument>.Sort.Descending("Timestamp"))
                .Limit(100)
                .ToList();

            return View(logs);
        }
    }
}
