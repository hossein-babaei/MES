using MES.Application.Library.Enums;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;

namespace MES.Infra.Data.MongoClient.Models
{
    //public class LogMonitorModel
    //{
    //    [BsonId]
    //    [BsonRepresentation(BsonType.ObjectId)]
    //    public string Id { get; set; }
    //    public string Level { get; set; }
    //    public DateTime UtcTimeStamp { get; set; }
    //    public BsonDocument MessageTemplate { get; set; }
    //    public string RenderedMessage { get; set; }
    //    public LogMonitorModelProperty Properties { get; set; }
    //    public BsonDocument Extra { get; set; }
    //}

    //public class LogMonitorModelProperty
    //{
    //    public int EventType { get; set; }
    //    public string UserId { get; set; }
    //    public string ActionId { get; set; }
    //    public string Path { get; set; }
    //    public BsonDocument Extra { get; set; }
    //}

    //public class LogMonitorWithPageModel
    //{
    //    public List<LogMonitorModel> Data { get; set; }
    //    public long TotalItemCount { get; set; }
    //    public int PageNumber { get; set; }
    //    public int PageSize { get; set; }
    //    public int LastPage { get; set; }
    //}

    public class LogMonitorPageModel
    {
        public List<LogMonitorModel> Data { get; set; }
        public long TotalItemCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int LastPage { get; set; }
    }

    public class LogMonitorModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string Level { get; set; }
        public DateTime UtcTimeStamp { get; set; }
        public string RenderedMessage { get; set; }
        public SystemLogEventType EventType { get; set; }
        public string Path { get; set; }
        public string UserId { get; set; }
        public string UserFullname { get; set; }
        public string ActionId { get; set; }
        public long? FunctionId { get; set; }
        public string FunctionName { get; set; }
        public long? SubModuleId { get; set; }
        public string SubModuleName { get; set; }
        public long? ModuleId { get; set; }
        public string ModuleName { get; set; }
    }
}
