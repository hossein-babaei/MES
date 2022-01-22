using MES.Infra.Data.MongoClient.Models;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using System.Threading.Tasks;

namespace MES.Infra.Data.MongoClient.Services
{
    public class LogMonitorItemDetailService
    {
        private readonly IMongoCollection<LogMonitorItemDetailModel> _logMonitorCollection;

        public LogMonitorItemDetailService()
        {
            BsonClassMap.RegisterClassMap<LogMonitorItemDetailModel>(map =>
            {
                map.AutoMap();
                map.MapExtraElementsMember(c => c.Extra);
                BsonClassMap.RegisterClassMap<LogMonitorModelProperty>(map =>
                {
                    map.AutoMap();
                    map.MapExtraElementsMember(c => c.Extra);

                });
            });

            _logMonitorCollection = new MongoDriver().database.GetCollection<LogMonitorItemDetailModel>(MongoDriverConfig.CollectionName);
        }

        public async Task<LogMonitorItemDetailModel> GetByPropertyIdAsync(string id) =>
            await _logMonitorCollection.Find(a => a.Properties.Id == id).FirstOrDefaultAsync();
    }
}
