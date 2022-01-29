using MES.Infra.Data.MongoClient.Models;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MES.Infra.Data.MongoClient;

namespace MES.Infra.Data.MongoClient.Services
{
    public class LogMonitorService
    {
        private readonly IMongoCollection<LogMonitorModel> _logMonitorCollection;

        public LogMonitorService()
        {
            BsonClassMap.RegisterClassMap<LogMonitorModel>(map =>
            {
                map.AutoMap();
                map.MapExtraElementsMember(c => c.Extra);
                BsonClassMap.RegisterClassMap<LogMonitorModelProperty>(map =>
                {
                    map.AutoMap();
                    map.MapExtraElementsMember(c => c.Extra);

                });
            });

            _logMonitorCollection = new MongoDriver().database.GetCollection<LogMonitorModel>(MongoDriverConfig.CollectionName);
        }

        public async Task<LogMonitorWithPageModel> GetAsync(int pageNumber, int pageSize)
        {

            
            var filter = MakeQueryFilter.GetFilters3<LogMonitorModel>("Properties.EventType"); //Builders<LogMonitorModel>.Filter.Exists(a => a.Properties.EventType, true);
           var sort = Builders<LogMonitorModel>.Sort.Descending(a => a.UtcTimeStamp);
            var data = await _logMonitorCollection.Find(filter).Sort(sort).Skip((pageNumber - 1) * pageSize).Limit(pageSize).ToListAsync();
            var totalItemCount = await _logMonitorCollection.CountDocumentsAsync(filter);

            return new LogMonitorWithPageModel 
            { 
                Data = data,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalItemCount = totalItemCount,
                LastPage = (int)Math.Ceiling(Convert.ToDouble(totalItemCount) / Convert.ToDouble(pageSize))
            };
        }
    }
}
