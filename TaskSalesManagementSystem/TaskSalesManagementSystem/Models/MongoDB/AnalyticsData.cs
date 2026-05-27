// Week 9 Day 3 - MongoDB Analytics Data Model
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TaskSalesManagementSystem.Models.MongoDB
{
    public class AnalyticsData
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("metricName")]
        public string MetricName { get; set; } = string.Empty;

        [BsonElement("metricValue")]
        public double MetricValue { get; set; }

        [BsonElement("category")]
        public string Category { get; set; } = string.Empty; // Sales, Tasks, Employee

        [BsonElement("period")]
        public string Period { get; set; } = string.Empty; // Daily, Weekly, Monthly

        [BsonElement("tags")]
        public List<string> Tags { get; set; } = new();

        [BsonElement("metadata")]
        public Dictionary<string, object>? Metadata { get; set; }

        [BsonElement("recordedAt")]
        public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
    }
}