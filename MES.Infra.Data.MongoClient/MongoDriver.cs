using MongoDB.Driver;

namespace MES.Infra.Data.MongoClient
{
    public class MongoDriver
    {
        public IMongoDatabase database { get; set; }

        public MongoDriver()
        {
            IMongoClient client = new MongoDB.Driver.MongoClient(MongoDriverConfig.ConnctionString);
            database = client.GetDatabase(MongoDriverConfig.DatabaseName);
        }
    }

}
