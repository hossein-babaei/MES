using MongoDB.Bson;

namespace MES.Infra.Data.MongoClient
{
    public class MongoDriverConfig
    {
        public const string DatabaseName = "local";
        public const string ConnctionString = "mongodb://localhost:27017/";
        public const string CollectionName = "MesLog";
    }
}
