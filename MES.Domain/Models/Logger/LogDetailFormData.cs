using MongoDB.Bson;

namespace MES.Domain.Models.Logger
{
    public class LogDetailFormData
    {
        public LogDetailFormData(BsonString key, BsonString value)
        {
            Key = key;
            Value = value;
        }

        public BsonString Key { get; set; }
        public BsonString Value { get; set; }
    }
}
