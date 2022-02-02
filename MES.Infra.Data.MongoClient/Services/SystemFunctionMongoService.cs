using MES.Infra.Data.MongoClient.Models;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Infra.Data.MongoClient.Services
{
    public class SystemFunctionMongoService
    {
        private readonly IMongoCollection<SystemFunction> _systemFunction;

        public SystemFunctionMongoService()
        {
            _systemFunction = new MongoDriver().Database.GetCollection<SystemFunction>(MongoDriverConfig.CollectionName);
        }

        public async Task<List<SystemFunction>> GetAsync() =>
        await _systemFunction.Find(_ => true).ToListAsync();

        public async Task<SystemFunction> GetAsync(long id) =>
            await _systemFunction.Find(a => a.Id == id).FirstOrDefaultAsync();

        public async Task CreateAsync(SystemFunction newFunction) =>
            await _systemFunction.InsertOneAsync(newFunction);

        public async Task UpdateAsync(long id, SystemFunction updatedFunction) =>
            await _systemFunction.ReplaceOneAsync(a => a.Id == id, updatedFunction);

        public async Task RemoveAsync(long id) =>
            await _systemFunction.DeleteOneAsync(a => a.Id == id);
    }
}
