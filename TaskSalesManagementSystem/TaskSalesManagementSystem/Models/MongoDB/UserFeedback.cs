// Week 9 Day 3 - MongoDB User Feedback Model
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TaskSalesManagementSystem.Models.MongoDB
{
    public class UserFeedback
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("taskId")]
        public int TaskId { get; set; }

        [BsonElement("userId")]
        public string UserId { get; set; } = string.Empty;

        [BsonElement("userName")]
        public string UserName { get; set; } = string.Empty;

        [BsonElement("rating")]
        public int Rating { get; set; } // 1-5

        [BsonElement("comment")]
        public string Comment { get; set; } = string.Empty;

        [BsonElement("category")]
        public string Category { get; set; } = string.Empty; // TaskQuality, Communication, Timeliness

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}