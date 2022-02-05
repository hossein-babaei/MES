using MES.Infra.Data.MongoClient.Models;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Threading.Tasks;

namespace MES.Infra.Data.MongoClient.Services
{
    public class LogMonitorService
    {
        private readonly IMongoCollection<LogDetail> _logDetail;
        private readonly IMongoCollection<LogMonitorModel> _logMonitorCollection;

        public LogMonitorService()
        {
            _logDetail = new MongoDriver().Database.GetCollection<LogDetail>(MongoDriverConfig.CollectionName);

            _logMonitorCollection = new MongoDriver().Database.GetCollection<LogMonitorModel>("LogMonitor_view");
        }

        public async Task<LogMonitorPageModel> GetAsync(int pageNumber, int pageSize)
        {
            var data = await _logMonitorCollection.Find(Builders<LogMonitorModel>.Filter.Empty).Skip((pageNumber - 1) * pageSize).Limit(pageSize).ToListAsync();
            var totalItemCount = await _logDetail.CountDocumentsAsync(Builders<LogDetail>.Filter.Exists(a => a.Properties.EventType, true));

            return new LogMonitorPageModel
            {
                Data = data,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalItemCount = totalItemCount,
                LastPage = (int)Math.Ceiling(Convert.ToDouble(totalItemCount) / Convert.ToDouble(pageSize))
            };
        }

        public async Task<LogMonitorPageModel> GetAsync(BsonDocument filters, int pageNumber, int pageSize)
        {
            var data = await _logMonitorCollection.Find(filters).Skip((pageNumber - 1) * pageSize).Limit(pageSize).ToListAsync();
            var totalItemCount = await _logDetail.CountDocumentsAsync(Builders<LogDetail>.Filter.Exists(a => a.Properties.EventType, true));

            return new LogMonitorPageModel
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
