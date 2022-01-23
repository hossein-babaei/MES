using MES.Application.Library.Enums;
using MES.Infra.Data.MongoClient.Models;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Infra.Data.MongoClient.Services
{
    public class EntityModifiedLogDataService
    {
        private readonly IMongoCollection<EntityModifiedLogModel> _logDetail;

        public EntityModifiedLogDataService()
        {
            BsonClassMap.RegisterClassMap<EntityModifiedLogModel>(map =>
            {
                map.AutoMap();
                map.MapExtraElementsMember(c => c.Extra);
                BsonClassMap.RegisterClassMap<EntityModifiedLogModelProperties>(map =>
                {
                    map.AutoMap();
                    map.MapExtraElementsMember(c => c.Extra);

                });
            });

            _logDetail = new MongoDriver().database.GetCollection<EntityModifiedLogModel>(MongoDriverConfig.CollectionName);
        }
        public async Task<List<EntityModifiedLogModel>> GetAsync()
        {
            //var filter = Builders<EntityModifiedLogModel>.Filter.Where(a => a.Properties.FormData.Where(b => b.CurrentValue.Contains("8:45") || b.OriginalValue.Contains("8:45")).Any());
            //var a = _logDetail.Find(filter).ToList();
            return await _logDetail.Find(a => a.Properties.EventType.Equals((int)SystemLogEventType.UpdateItem)).ToListAsync();
        }

        public async Task<EntityModifiedLogModel> GetAsync(string id) =>
            await _logDetail.Find(a => a.Id == id).FirstOrDefaultAsync();

        public async Task CreateAsync(EntityModifiedLogModel newLog) =>
            await _logDetail.InsertOneAsync(newLog);

        public async Task UpdateAsync(string id, EntityModifiedLogModel updatedLog) =>
            await _logDetail.ReplaceOneAsync(a => a.Id == id, updatedLog);

        public async Task RemoveAsync(string id) =>
            await _logDetail.DeleteOneAsync(a => a.Id == id);
    }
}
