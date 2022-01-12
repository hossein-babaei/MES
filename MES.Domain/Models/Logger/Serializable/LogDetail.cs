using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MES.Domain.Models.Logger.Serializable
{
    public class LogDetail : Log
    {
        public LogDetailProperty Properties { get; set; }
    }

    public class LogDetailProperty
    {
        public BsonInt32 EventType { get; set; }
        public BsonString UserId { get; set; }
    }
}
