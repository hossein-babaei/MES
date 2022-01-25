using MES.Infra.Data.MongoClient.Models;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Infra.Data.MongoClient.Services
{
    public class SystemModuleMongoService
    {
        private readonly IMongoCollection<SystemModule> _systemModule;

        public SystemModuleMongoService()
        {
            _systemModule = new MongoDriver().database.GetCollection<SystemModule>(MongoDriverConfig.CollectionName);
        }

        public async Task<List<SystemModule>> GetAsync() =>
        await _systemModule.Find(_ => true).ToListAsync();

        public async Task<SystemModule> GetAsync(long id) =>
            await _systemModule.Find(a => a.Id == id).FirstOrDefaultAsync();

        public async Task CreateAsync(SystemModule newModule) =>
            await _systemModule.InsertOneAsync(newModule);

        public async Task UpdateAsync(long id, SystemModule updatedModule) =>
            await _systemModule.ReplaceOneAsync(a => a.Id == id, updatedModule);

        public async Task RemoveAsync(long id) =>
            await _systemModule.DeleteOneAsync(a => a.Id == id);
    }
}
