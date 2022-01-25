using MES.Infra.Data.MongoClient.Models;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Infra.Data.MongoClient.Services
{
    public class SystemSubModuleMongoService
    {
        private readonly IMongoCollection<SystemSubModule> _systemSubModule;

        public SystemSubModuleMongoService()
        {
            _systemSubModule = new MongoDriver().database.GetCollection<SystemSubModule>(MongoDriverConfig.CollectionName);
        }

        public async Task<List<SystemSubModule>> GetAsync() =>
        await _systemSubModule.Find(_ => true).ToListAsync();

        public async Task<SystemSubModule> GetAsync(long id) =>
            await _systemSubModule.Find(a => a.Id == id).FirstOrDefaultAsync();

        public async Task CreateAsync(SystemSubModule newSubModule) =>
            await _systemSubModule.InsertOneAsync(newSubModule);

        public async Task UpdateAsync(long id, SystemSubModule updatedSubModule) =>
            await _systemSubModule.ReplaceOneAsync(a => a.Id == id, updatedSubModule);

        public async Task RemoveAsync(long id) =>
            await _systemSubModule.DeleteOneAsync(a => a.Id == id);
    }
}
