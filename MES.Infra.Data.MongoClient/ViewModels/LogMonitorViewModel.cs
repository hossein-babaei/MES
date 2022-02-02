using MES.Application.Library.Enums;
using MES.Infra.Data.MongoClient.Models;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;

namespace MES.Infra.Data.MongoClient.ViewModels
{
    public class LogMonitorViewModel
    {
        public List<LogMonitorMasterViewModel> Data { get; set; }
        public long TotalItemCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int LastPage { get; set; }
    }

    public class LogMonitorMasterViewModel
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
        public long FunctionId { get; set; }
        public string FunctionName { get; set; }
        public long SubModuleId { get; set; }
        public string SubModuleName { get; set; }
        public long ModuleId { get; set; }
        public string ModuleName { get; set; }
    }

    public class LogMonitorDetailViewModel
    {
        public string Level { get; set; }
        public DateTime UtcTimeStamp { get; set; }
        public string RenderedMessage { get; set; }
        public SystemLogEventType EventType { get; set; }
        public string UserId { get; set; }
        public string UserFullname { get; set; }
        public string Method { get; set; }
        public string MachineName { get; set; }
        public string EnvironmentUserName { get; set; }
        public string ActionId { get; set; }
        public string ActionName { get; set; }
        public string RequestId { get; set; }
        public string RequestPath { get; set; }
        public string ClientIp { get; set; }
        public string ActionDisplayName { get; set; }
        public string ClientAgent { get; set; }
        public List<LogDetailFormFile> FormFiles { get; set; }
        public List<LogCreateFormData> CreateFormData { get; set; }
        public List<LogDeleteFormData> DeleteFormData { get; set; }
        public List<LogUpdateFormData> UpdateFormData { get; set; }
    }
}
