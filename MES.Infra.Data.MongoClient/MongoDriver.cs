using MongoDB.Bson;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Infra.Data.MongoClient
{
    public class MongoDriver
    {
        public IMongoDatabase Database { get; set; }

        public MongoDriver()
        {
            IMongoClient client = new MongoDB.Driver.MongoClient(MongoDriverConfig.ConnctionString);
            Database = client.GetDatabase(MongoDriverConfig.DatabaseName);
        }

        public async Task CreateMongoViewAsync((string Name, BsonDocument Command) input)
        {
            var names = await Database.ListCollectionNamesAsync().Result.ToListAsync();

            if (!names.Any(a => a == input.Name))
                await Database.RunCommandAsync<BsonDocument>(input.Command);
        }

        public async Task CreateMongoViewAsync(List<(string Name, BsonDocument Command)> inputList)
        {
            var names = await Database.ListCollectionNamesAsync().Result.ToListAsync();

            foreach (var input in inputList)
                if (!names.Any(a => a == input.Name))
                    await Database.RunCommandAsync<BsonDocument>(input.Command);
        }
    }

}
