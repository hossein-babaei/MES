using MongoDB.Bson;

namespace MES.Domain.Models.Logger.Serializable
{
    public class Log
    {
        public BsonObjectId _id { get; set; }
        public BsonString Level { get; set; }
        public BsonDateTime UtcTimeStamp { get; set; }
        public BsonString RenderedMessage { get; set; }
    }
}
