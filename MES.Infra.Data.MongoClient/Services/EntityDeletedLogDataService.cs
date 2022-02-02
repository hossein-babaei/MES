using MES.Application.Library.Enums;
using MES.Infra.Data.MongoClient.Models;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Infra.Data.MongoClient.Services
{
    public class EntityDeletedLogDataService
    {
        private readonly IMongoCollection<EntityDeletedLogModel> _logDetail;

        public EntityDeletedLogDataService()
        {
            BsonClassMap.RegisterClassMap<EntityDeletedLogModel>(map =>
            {
                map.AutoMap();
                map.MapExtraElementsMember(c => c.Extra);
                BsonClassMap.RegisterClassMap<EntityDeletedLogModelProperties>(map =>
                {
                    map.AutoMap();
                    map.MapExtraElementsMember(c => c.Extra);

                });
            });

            _logDetail = new MongoDriver().Database.GetCollection<EntityDeletedLogModel>(MongoDriverConfig.CollectionName);
        }
        public async Task<List<EntityDeletedLogModel>> GetAsync() =>
        await _logDetail.Find(a => a.Properties.EventType.Equals((int)SystemLogEventType.DeleteItem)).ToListAsync();

        public async Task<EntityDeletedLogModel> GetAsync(string id) =>
            await _logDetail.Find(a => a.Id == id).FirstOrDefaultAsync();

        public async Task CreateAsync(EntityDeletedLogModel newLog) =>
            await _logDetail.InsertOneAsync(newLog);

        public async Task UpdateAsync(string id, EntityDeletedLogModel updatedLog) =>
            await _logDetail.ReplaceOneAsync(a => a.Id == id, updatedLog);

        public async Task RemoveAsync(string id) =>
            await _logDetail.DeleteOneAsync(a => a.Id == id);
    }
}
