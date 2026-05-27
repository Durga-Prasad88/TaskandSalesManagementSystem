// Week 9 Day 3 - MongoDB Service Implementation with Aggregation Pipelines
using MongoDB.Driver;
using TaskSalesManagementSystem.Data;
using TaskSalesManagementSystem.Models.MongoDB;
using TaskSalesManagementSystem.Services.Interfaces;

namespace TaskSalesManagementSystem.Services
{
    public class MongoService : IMongoService
    {
        private readonly MongoDbContext _mongo;

        public MongoService(MongoDbContext mongo)
        {
            _mongo = mongo;
        }

        // Week 9 Day 1 - Log Operations
        public async Task AddLogAsync(string level, string message, string source,
            string? userId = null, string action = "")
        {
            var log = new LogEntry
            {
                Level = level,
                Message = message,
                Source = source,
                UserId = userId,
                Action = action,
                Timestamp = DateTime.UtcNow
            };
            await _mongo.Logs.InsertOneAsync(log);
        }

        public async Task<IEnumerable<LogEntry>> GetLogsAsync(string? level = null,
            DateTime? from = null, int limit = 100)
        {
            var filterBuilder = Builders<LogEntry>.Filter;
            var filter = filterBuilder.Empty;

            if (!string.IsNullOrEmpty(level))
                filter &= filterBuilder.Eq(l => l.Level, level);
            if (from.HasValue)
                filter &= filterBuilder.Gte(l => l.Timestamp, from.Value);

            return await _mongo.Logs
                .Find(filter)
                .SortByDescending(l => l.Timestamp)
                .Limit(limit)
                .ToListAsync();
        }

        // Week 9 Day 3 - Feedback Operations
        public async Task AddFeedbackAsync(UserFeedback feedback)
        {
            await _mongo.Feedbacks.InsertOneAsync(feedback);
        }

        public async Task<IEnumerable<UserFeedback>> GetFeedbackByTaskAsync(int taskId)
        {
            return await _mongo.Feedbacks
                .Find(f => f.TaskId == taskId)
                .SortByDescending(f => f.CreatedAt)
                .ToListAsync();
        }

        public async Task<double> GetAverageRatingByTaskAsync(int taskId)
        {
            var feedbacks = await _mongo.Feedbacks
                .Find(f => f.TaskId == taskId)
                .ToListAsync();
            return feedbacks.Any() ? feedbacks.Average(f => f.Rating) : 0;
        }

        // Week 9 Day 5 - MongoDB Aggregation Pipelines for User Activity Reports
        public async Task RecordAnalyticsAsync(AnalyticsData data)
        {
            await _mongo.Analytics.InsertOneAsync(data);
        }

        public async Task<IEnumerable<AnalyticsData>> GetAnalyticsAsync(string category, string period)
        {
            return await _mongo.Analytics
                .Find(a => a.Category == category && a.Period == period)
                .SortByDescending(a => a.RecordedAt)
                .ToListAsync();
        }

        // Week 9 Day 5 - Advanced MongoDB Aggregation Pipeline
        public async Task<object> GetUserActivityReportAsync(string userId, DateTime from, DateTime to)
        {
            var logFilter = Builders<LogEntry>.Filter.And(
                Builders<LogEntry>.Filter.Eq(l => l.UserId, userId),
                Builders<LogEntry>.Filter.Gte(l => l.Timestamp, from),
                Builders<LogEntry>.Filter.Lte(l => l.Timestamp, to)
            );

            var logs = await _mongo.Logs.Find(logFilter).ToListAsync();
            var feedbacks = await _mongo.Feedbacks
                .Find(f => f.UserId == userId)
                .ToListAsync();

            return new
            {
                UserId = userId,
                Period = new { From = from, To = to },
                TotalActions = logs.Count,
                ActionBreakdown = logs.GroupBy(l => l.Action)
                    .Select(g => new { Action = g.Key, Count = g.Count() }),
                ErrorCount = logs.Count(l => l.Level == "Error"),
                FeedbackGiven = feedbacks.Count,
                AverageFeedbackRating = feedbacks.Any() ? feedbacks.Average(f => f.Rating) : 0
            };
        }

        public async Task<IEnumerable<object>> GetAggregatedAnalyticsAsync(string metricName)
        {
            var result = await _mongo.Analytics
                .Find(a => a.MetricName == metricName)
                .SortByDescending(a => a.RecordedAt)
                .ToListAsync();

            return result.GroupBy(a => a.Period)
                .Select(g => (object)new
                {
                    Period = g.Key,
                    AverageValue = g.Average(a => a.MetricValue),
                    MaxValue = g.Max(a => a.MetricValue),
                    MinValue = g.Min(a => a.MetricValue),
                    Count = g.Count()
                });
        }
    }
}