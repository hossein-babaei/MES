using MES.Infra.Data.MongoClient.Models;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MES.Infra.Data.MongoClient;
using System.Diagnostics;

namespace MES.Infra.Data.MongoClient.Services
{
    public class LogMonitorService
    {
        private readonly IMongoCollection<LogMonitorModel> _logMonitorCollection;

        public LogMonitorService()
        {
            _logMonitorCollection = new MongoDriver().Database.GetCollection<LogMonitorModel>("LogMonitor_view");
        }

        public async Task<LogMonitorPageModel> GetAsync(int pageNumber, int pageSize)
        {
            //var filter = Builders<LogMonitorModel>.Filter.Exists(a => a.Properties.EventType, true);
            var sort = Builders<LogMonitorModel>.Sort.Descending(a => a.UtcTimeStamp);
            try
            {
                //var y = await _logMonitorCollection.Find(_ => true).ToListAsync();
                
                await _logMonitorCollection.Find(Builders<LogMonitorModel>.Filter.Empty).Sort(sort).Skip((pageNumber - 1) * pageSize).Limit(pageSize).ForEachAsync(monitor => {
                    Debug.WriteLine(monitor.ModuleName);
                });
            }
            catch (Exception e)
            {

                throw;
            }
            var data = await _logMonitorCollection.Find(_ => true).Sort(sort).Skip((pageNumber - 1) * pageSize).Limit(pageSize).ToListAsync();
            var totalItemCount = await _logMonitorCollection.CountDocumentsAsync(_ => true);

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
