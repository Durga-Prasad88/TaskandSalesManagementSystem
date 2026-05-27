// Week 9 Day 3 - MongoDB Service Interface
using TaskSalesManagementSystem.Models.MongoDB;

namespace TaskSalesManagementSystem.Services.Interfaces
{
    public interface IMongoService
    {
        // Logs
        Task AddLogAsync(string level, string message, string source, string? userId = null, string action = "");
        Task<IEnumerable<LogEntry>> GetLogsAsync(string? level = null, DateTime? from = null, int limit = 100);

        // Feedback
        Task AddFeedbackAsync(UserFeedback feedback);
        Task<IEnumerable<UserFeedback>> GetFeedbackByTaskAsync(int taskId);
        Task<double> GetAverageRatingByTaskAsync(int taskId);

        // Analytics
        Task RecordAnalyticsAsync(AnalyticsData data);
        Task<IEnumerable<AnalyticsData>> GetAnalyticsAsync(string category, string period);
        Task<object> GetUserActivityReportAsync(string userId, DateTime from, DateTime to);
        Task<IEnumerable<object>> GetAggregatedAnalyticsAsync(string metricName);
    }
}