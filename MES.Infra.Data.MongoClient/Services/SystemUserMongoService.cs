using MES.Infra.Data.MongoClient.Models;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Infra.Data.MongoClient.Services
{
    public class SystemUserMongoService
    {
        private readonly IMongoCollection<SystemUser> _systemUser;

        public SystemUserMongoService()
        {
            _systemUser = new MongoDriver().database.GetCollection<SystemUser>(MongoDriverConfig.CollectionName);
        }

        public async Task<List<SystemUser>> GetAsync() =>
        await _systemUser.Find(_ => true).ToListAsync();

        public async Task<SystemUser> GetAsync(string id) =>
            await _systemUser.Find(a => a.Id == id).FirstOrDefaultAsync();

        public async Task CreateAsync(SystemUser newUser) =>
            await _systemUser.InsertOneAsync(newUser);

        public async Task UpdateAsync(string id, SystemUser updatedUser) =>
            await _systemUser.ReplaceOneAsync(a => a.Id == id, updatedUser);

        public async Task RemoveAsync(string id) =>
            await _systemUser.DeleteOneAsync(a => a.Id == id);
    }
}
