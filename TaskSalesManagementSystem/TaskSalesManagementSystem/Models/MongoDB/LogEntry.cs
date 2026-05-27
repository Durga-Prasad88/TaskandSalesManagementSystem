// Week 9 Day 1 - MongoDB Log Entry Model
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TaskSalesManagementSystem.Models.MongoDB
{
    public class LogEntry
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("level")]
        public string Level { get; set; } = "Info"; // Info, Warning, Error, Critical

        [BsonElement("message")]
        public string Message { get; set; } = string.Empty;

        [BsonElement("source")]
        public string Source { get; set; } = string.Empty;

        [BsonElement("userId")]
        public string? UserId { get; set; }

        [BsonElement("action")]
        public string Action { get; set; } = string.Empty;

        [BsonElement("ipAddress")]
        public string? IpAddress { get; set; }

        [BsonElement("additionalData")]
        public Dictionary<string, object>? AdditionalData { get; set; }

        [BsonElement("timestamp")]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}