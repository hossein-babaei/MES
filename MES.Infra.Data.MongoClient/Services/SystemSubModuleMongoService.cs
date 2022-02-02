using MES.Infra.Data.MongoClient.Models;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;

namespace MES.Infra.Data.MongoClient.Services
{
    public class SystemSubModuleMongoService
    {
        private readonly IMongoCollection<SystemSubModule> _systemSubModule;

        public SystemSubModuleMongoService()
        {
            _systemSubModule = new MongoDriver().Database.GetCollection<SystemSubModule>(nameof(SystemSubModule));
        }

        public void GetLogView(string userId)
        {
            var db =  new MongoDriver().database.GetCollection<ViewModels.LogMonitorMasterViewModel>("LogMonitor_view");

           var x =  db.Find(a => a.Path.Equals("/") && 
           (a.EventType == Application.Library.Enums.SystemLogEventType.ActionExecuting || a.EventType == Application.Library.Enums.SystemLogEventType.ActionExecuted)
           && a.UserId.Equals(userId)
           ).ToList();
        }

        public async Task<List<SystemSubModule>> ExistsAsync()
        {
            var localField = new StringFieldDefinition<SystemSubModule, BsonInt64>("SubModuleId");

            var foreignField = new StringFieldDefinition<SystemFunction, BsonDocument>("SubModuleId");
            var asField = new StringFieldDefinition<SystemSubModule, BsonDocument>("function");


            var lookUpBosonDocument = new BsonDocument()
                        .Add("from", "SystemFunction")
                        .Add("localField", "SubModuleId")
                        .Add("foreignField", "SubModuleId")
                        .Add("as", "function");

            var existsBsonDocument = new BsonDocument()
                                .Add("$exists", false);
            var matchBsonDocument = new BsonDocument()
                        .Add("function.SubModuleId", existsBsonDocument);

            var projectBsonDocument = new BsonDocument()
                        .Add("_id", true)
                        .Add("Code", true)
                        .Add("ModuleId", true)
                        .Add("Name", true)
                        .Add("Note", true)
                        .Add("RowId", true)
                        .Add("ShortName", true)
                        .Add("SubModuleId", true)
                        .Add("RowVersion", true);

            var a = new BsonDocument("$lookup", lookUpBosonDocument);

            var z = new BsonDocument[]
            {
                a,
                new BsonDocument("$match",matchBsonDocument),
                new BsonDocument("$project",projectBsonDocument )
            }.ToJson();
            var g = MongoDB.Bson.Serialization.BsonSerializer.Deserialize<BsonDocument[]>(z);
            PipelineDefinition<SystemSubModule, SystemSubModule> pipeline = MongoDB.Bson.Serialization.BsonSerializer.Deserialize<List<BsonDocument>>(z);
            var y = _systemSubModule.AggregateAsync(pipeline).Result.ToList();




            //var x = await _systemSubModule.Aggregate().Lookup<SystemFunction, SystemSubModule>("SystemFunction", localField, foreignField, asField).
            //    Match(Builders<SystemSubModule>.Filter.Exists("function.SubModuleId"));

            return y;
        }


        public async Task<List<SystemSubModule>> GetAsync() =>
        await _systemSubModule.Find(_ => true).ToListAsync();

        public async Task<SystemSubModule> GetAsync(string id) =>
            await _systemSubModule.Find(a => a.Id == id).FirstOrDefaultAsync();

        public async Task CreateAsync(SystemSubModule newSubModule) =>
            await _systemSubModule.InsertOneAsync(newSubModule);

        public async Task UpdateAsync(string id, SystemSubModule updatedSubModule) =>
            await _systemSubModule.ReplaceOneAsync(a => a.Id == id, updatedSubModule);

        public async Task RemoveAsync(string id) =>
            await _systemSubModule.DeleteOneAsync(a => a.Id == id);
    }
}
