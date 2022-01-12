using MongoDB.Bson;
using System.Collections.Generic;

namespace MES.Domain.Models.Logger
{
    public class LogDetail
    {
        public BsonInt32 EventType { get; set; }
        public BsonString UserId { get; set; }
        public BsonString UserName { get; set; }
        public BsonString MethodType { get; set; }
        public BsonInt64 FunctionId { get; set; }
        public BsonString FunctionName { get; set; }
        public List<LogDetailFormData> FormCollection { get; set; }

        public LogDetail(BsonInt32 eventType, BsonString userId, BsonString userName, BsonString methodType, BsonInt64 functionId, BsonString functionName)
        {
            EventType = eventType;
            UserId = userId;
            UserName = userName;
            MethodType = methodType;
            FunctionId = functionId;
            FunctionName = functionName;
        }

        public LogDetail(BsonInt32 eventType, BsonString userId, BsonString userName, BsonString methodType, BsonInt64 functionId, BsonString functionName, List<LogDetailFormData> formCollection)
        {
            EventType = eventType;
            UserId = userId;
            UserName = userName;
            MethodType = methodType;
            FunctionId = functionId;
            FunctionName = functionName;
            FormCollection = formCollection;
        }
    }
}
