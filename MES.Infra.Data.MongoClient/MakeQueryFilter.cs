using MES.Infra.Data.MongoClient.SearchModels;
using MongoDB.Bson;
using MongoDB.Driver;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MES.Infra.Data.MongoClient
{
    public static class MakeQueryFilter
    {
        public static FilterDefinition<T> GetFilters2<T>(string column)
        {
            var c = new StringFieldDefinition<T, BsonString>(column);
            return Builders<T>.Filter.Eq<BsonString>(c, "1004");

        }

        public static FilterDefinition<T> GetFilters3<T>(string column)
        {
            var c = new StringFieldDefinition<T, BsonDateTime>("UtcTimeStamp");
            BsonDocument filter = new();

            filter.Add("$expr", new BsonDocument()
                    .Add("$regexMatch", new BsonDocument()
                            .Add("input", new BsonDocument()
                                    .Add("$toString", "$UtcTimeStamp")
                            )
                            .Add("regex", new BsonRegularExpression("679Z$"))
                    )
            );
            return filter; 
        }

        public static List<FilterDefinition<T>> GetFilters<T>(string inputData)
        {
            var list = new List<FilterDefinition<T>>();
            var data = JsonConvert.DeserializeObject<List<SearchDataModel>>(inputData);

            foreach (var item in data)
            {
                var c = new StringFieldDefinition<T>(item.Column);
                list.Add(Builders<T>.Filter.Exists(c, true));
            }
            return list;
        }
    }
}
