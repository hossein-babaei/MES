using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace MES.Infra.Data.MongoClient.Models
{
    public class SystemSubModule
    {
        //private readonly string _searchQueryJson;

        //public SystemSubModule()
        //{
        //    var lookUpBosonDocument = new BsonDocument()
        //                .Add("from", "SystemFunction")
        //                .Add("localField", "SubModuleId")
        //                .Add("foreignField", "SubModuleId")
        //                .Add("as", "function");

        //    var existsBsonDocument = new BsonDocument()
        //                        .Add("$exists", false);
        //    var matchBsonDocument = new BsonDocument()
        //                .Add("function.SubModuleId", existsBsonDocument);

        //    var projectBsonDocument = new BsonDocument()
        //                .Add("_id", true)
        //                .Add("Code", true)
        //                .Add("ModuleId", true)
        //                .Add("Name", true)
        //                .Add("Note", true)
        //                .Add("RowId", true)
        //                .Add("ShortName", true)
        //                .Add("SubModuleId", true)
        //                .Add("RowVersion", true);

        //    var searchQueryJson = new BsonDocument[]
        //    {
        //        new BsonDocument("$lookup", lookUpBosonDocument),
        //        new BsonDocument("$match",matchBsonDocument),
        //        new BsonDocument("$project",projectBsonDocument )
        //    }.ToJson();

        //    _searchQueryJson = searchQueryJson;
        //}

        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public long SubModuleId { get; set; }
        public string Name { get; set; }
        public string ShortName { get; set; }
        public string Code { get; set; }
        public string Note { get; set; }
        public long ModuleId { get; set; }
        public string RowId { get; set; }
        public byte[] RowVersion { get; set; }

        [JsonIgnore]
        public ICollection<SystemFunction> SystemFunctions_SystemSubModuleId { get; set; }
    }
}
