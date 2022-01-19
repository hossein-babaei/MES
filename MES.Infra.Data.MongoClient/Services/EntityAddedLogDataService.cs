using MES.Application.Library.Enums;
using MES.Infra.Data.MongoClient.Models;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Infra.Data.MongoClient.Services
{
    public class EntityAddedLogDataService
    {
        private readonly IMongoCollection<EntityAddedLogModel> _logDetail;

        public EntityAddedLogDataService()
        {
            BsonClassMap.RegisterClassMap<EntityAddedLogModel>(map =>
            {
                map.AutoMap();
                map.MapExtraElementsMember(c => c.Extra);
                BsonClassMap.RegisterClassMap<EntityAddedLogModelProperties>(map =>
                {
                    map.AutoMap();
                    map.MapExtraElementsMember(c => c.Extra);

                });
            });

            _logDetail = new MongoDriver().database.GetCollection<EntityAddedLogModel>(MongoDriverConfig.CollectionName);
        }
        public async Task<List<EntityAddedLogModel>> GetAsync() =>
        await _logDetail.Find(a => a.Properties.EventType.Equals((int)SystemLogEventType.AddItem)).ToListAsync();

        public async Task<EntityAddedLogModel> GetAsync(string id) =>
            await _logDetail.Find(a => a.Id == id).FirstOrDefaultAsync();

        public async Task CreateAsync(EntityAddedLogModel newLog) =>
            await _logDetail.InsertOneAsync(newLog);

        public async Task UpdateAsync(string id, EntityAddedLogModel updatedLog) =>
            await _logDetail.ReplaceOneAsync(a => a.Id == id, updatedLog);

        public async Task RemoveAsync(string id) =>
            await _logDetail.DeleteOneAsync(a => a.Id == id);
    }
}
