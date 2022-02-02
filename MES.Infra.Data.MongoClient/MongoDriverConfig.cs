using MongoDB.Bson;

namespace MES.Infra.Data.MongoClient
{
    public class MongoDriverConfig
    {
        public const string DatabaseName = "local";
        public const string ConnctionString = "mongodb://localhost:27017/";
        public const string CollectionName = "MesLog";

        //public string GetDatabaseViews()
        //{
        //    var bsonDoc = new BsonDocument()
        //        .Add("create", "LogMonitorView")
        //        .Add("viewOn", "MesLog")
        //        .Add("pipeline", new BsonDocument()
        //            .Add("$match", new BsonDocument()
        //            .Add("Properties.EventType", new BsonDocument()
        //                .Add("$exist", true))
        //            )
        //            .Add("$lookup", new BsonDocument()
        //                .Add("from", "SystemSecurityRoutes")
        //                .Add("localField", "Properties.Path")
        //                .Add("foreignField", ""))
        //        )

        //    return "";
        //}
    }
}
