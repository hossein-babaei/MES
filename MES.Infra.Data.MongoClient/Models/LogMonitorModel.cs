using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;

namespace MES.Infra.Data.MongoClient.Models
{
    public class LogMonitorModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string Level { get; set; }
        public DateTime UtcTimeStamp { get; set; }
        public BsonDocument MessageTemplate { get; set; }
        public string RenderedMessage { get; set; }
        public LogMonitorModelProperty Properties { get; set; }
        public BsonDocument Extra { get; set; }
    }

    public class LogMonitorModelProperty
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public int EventType { get; set; }
        public string UserId { get; set; }
        public string ActionId { get; set; }
        public string Path { get; set; }
        public BsonDocument Extra { get; set; }
    }

    public class LogMonitorWithPageModel
    {
        public List<LogMonitorModel> Data { get; set; }
        public long TotalItemCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int LastPage { get; set; }
    }

}
