using MongoDB.Driver;
using LeaveService.Entities;
using Microsoft.Extensions.Configuration;

namespace LeaveService.Data
{
    public class LeaveDbContext
    {
        private readonly IMongoDatabase _database;
        public IMongoCollection<Leave> Leaves => _database.GetCollection<Leave>("Leaves");

        public LeaveDbContext(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("MongoDb");
            var mongoUrl = new MongoUrl(connectionString);
            var client = new MongoClient(mongoUrl);
            _database = client.GetDatabase(mongoUrl.DatabaseName);
        }
    }
}

