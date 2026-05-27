// Week 9 Day 1 - MongoDB Context Configuration
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using TaskSalesManagementSystem.Models.MongoDB;

namespace TaskSalesManagementSystem.Data
{
    public class MongoDbSettings
    {
        public string ConnectionString { get; set; } = string.Empty;
        public string DatabaseName { get; set; } = string.Empty;
    }

    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IOptions<MongoDbSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            _database = client.GetDatabase(settings.Value.DatabaseName);
        }

        // Week 9 Day 1 - MongoDB Collections
        public IMongoCollection<LogEntry> Logs =>
            _database.GetCollection<LogEntry>("Logs");

        public IMongoCollection<UserFeedback> Feedbacks =>
            _database.GetCollection<UserFeedback>("Feedbacks");

        public IMongoCollection<AnalyticsData> Analytics =>
            _database.GetCollection<AnalyticsData>("Analytics");
    }
}