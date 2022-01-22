using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MES.Infra.Data.MongoClient.Models
{
    public class LogMonitorItemDetailModel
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

    public class LogMonitorItemDetailPropertiesModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public int EventType { get; set; }
        public string Method { get; set; }
        public string UserId { get; set; }
        public string MachineName { get; set; }
        public string EnvironmentUserName { get; set; }
        [BsonElement("contentRoot")]
        public string ContentRoot { get; set; }
        public string ActionId { get; set; }
        public string ActionName { get; set; }
        public string RequestId { get; set; }
        public string RequestPath { get; set; }
        public string ClientIp { get; set; }
        public string ActionDisplayName { get; set; }
        public List<LogDetailFormFile> FormFiles { get; set; }
        public List<LogCreateFormData> CreateFormData { get; set; }
        public List<LogDeleteFormData> DeleteFormData { get; set; }
        public List<LogUpdateFormData> UpdateFormData { get; set; }
        public BsonDocument Extra { get; set; }
    }
}
