using MES.Infra.Data.MongoClient.Models;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Infra.Data.MongoClient.Services
{
    public class LogDetailService
    {
        private readonly IMongoCollection<LogDetail> _logDetail;

        public LogDetailService()
        {
            BsonClassMap.RegisterClassMap<LogDetail>(map =>
            {
                map.AutoMap();
                map.MapExtraElementsMember(c => c.Extra);
                BsonClassMap.RegisterClassMap<LogDetailProperty>(map =>
                {
                    map.AutoMap();
                    map.MapExtraElementsMember(c => c.Extra);

                });
            });

            _logDetail = new MongoDriver().database.GetCollection<LogDetail>(MongoDriverConfig.CollectionName);
        }

        public async Task<List<LogDetail>> GetAsync() =>
        await _logDetail.Find(_ => true).ToListAsync();

        public async Task<List<LogDetail>> GetAsync(int eventType) =>
        await _logDetail.Find(a => a.Properties.EventType.Equals(eventType)).ToListAsync();

        public async Task<List<LogDetail>> GetAsync(List<int> eventTypeList) =>
        await _logDetail.Find(a => eventTypeList.Contains(a.Properties.EventType)).ToListAsync();

        public async Task<LogDetail> GetAsync(string id) =>
            await _logDetail.Find(a => a.Id == id).FirstOrDefaultAsync();

        public async Task CreateAsync(LogDetail newLog) =>
            await _logDetail.InsertOneAsync(newLog);

        public async Task UpdateAsync(string id, LogDetail updatedLog) =>
            await _logDetail.ReplaceOneAsync(a => a.Id == id, updatedLog);

        public async Task RemoveAsync(string id) =>
            await _logDetail.DeleteOneAsync(a => a.Id == id);
    }
}
