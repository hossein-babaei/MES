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

        public static FilterDefinition<T> GetFilters<T>(string inputData)
        {
            var result = Builders<T>.Filter.Where(a => true);

            var data = JsonConvert.DeserializeObject<List<SearchDataModel>>(inputData);

            foreach (var item in data)
            {
                bool ignoreFollowing = false;
                if (item.ColumnType == "DateTime")
                {
                    var column = new StringFieldDefinition<T, BsonDateTime>(item.Column);
                    if (item.Month == 0)
                    {
                        var startDate = DateTime.Parse($"{item.Year}/1/1");
                        var endDate = new DateTime();
                        var endDay = "30";
                        bool isValid = false;
                        while (!isValid)
                            try
                            {
                                endDate = DateTime.Parse($"{item.Year}/12/{endDay}");
                                isValid = true;
                            }
                            catch (FormatException)
                            {
                                endDay = (Convert.ToInt32(endDay) - 1).ToString();
                            }

                        if (item.Status == 0)
                        {
                            if (item.Glue == "or")
                                result |= Builders<T>.Filter.Lt(column, startDate) | Builders<T>.Filter.Gt(column, endDate);
                            else if (item.Glue== "and")
                                result &= Builders<T>.Filter.Lt(column, startDate) | Builders<T>.Filter.Gt(column, endDate);
                        }
                        else
                        {
                            if (item.Glue == "or")
                                result |= Builders<T>.Filter.Gte(column, startDate) & Builders<T>.Filter.Lte(column, endDate);
                            else if (item.Glue == "and")
                                result &= Builders<T>.Filter.Gte(column, startDate) & Builders<T>.Filter.Lte(column, endDate);
                        }
                        ignoreFollowing = true;
                    }
                    else if (item.Month > 0 && item.Day == 0)
                    {
                        var startDate = DateTime.Parse($"{item.Year}/{item.Month}/1");
                        var endDate = new DateTime();
                        var endDay = "31";
                        bool isValid = false;
                        while (!isValid)
                            try
                            {
                                endDate = DateTime.Parse($"{item.Year}/{item.Month}/{endDay}");
                                isValid = true;
                            }
                            catch (FormatException)
                            {
                                endDay = (Convert.ToInt32(endDay) - 1).ToString();
                            }

                        if (item.Status == 0)
                        {
                            if (item.Glue == "or")
                                result |= Builders<T>.Filter.Lt(column, startDate) | Builders<T>.Filter.Gt(column, endDate);
                            else if (item.Glue == "and")
                                result &= Builders<T>.Filter.Lt(column, startDate) | Builders<T>.Filter.Gt(column, endDate);
                        }
                        else
                        {
                            if (item.Glue == "or")
                                result |= Builders<T>.Filter.Gte(column, startDate) & Builders<T>.Filter.Lte(column, endDate);
                            else if (item.Glue == "and")
                                result &= Builders<T>.Filter.Gte(column, startDate) & Builders<T>.Filter.Lte(column, endDate);
                        }
                        ignoreFollowing = true;
                    }
                }
                if (!ignoreFollowing)
                {
                    FilterDefinition<T> filter = Builders<T>.Filter.Where(a => true);
                    if (item.ColumnType == "DateTime")
                    {
                        var column = new StringFieldDefinition<T, BsonDateTime>(item.Column);

                        var date = new DateTime();
                        bool isValid = false;
                        while (!isValid)
                            try
                            {
                                date = DateTime.Parse($"{item.Year}/{item.Month}/{item.Day}");
                                isValid = true;
                            }
                            catch (FormatException)
                            {
                                item.Day--;
                            }

                        switch (item.Type)
                        {
                            case "eq":
                                filter = Builders<T>.Filter.Eq(column, date);
                                break;
                            case ">":
                                filter = Builders<T>.Filter.Gt(column, date);
                                break;
                            case "<":
                                filter = Builders<T>.Filter.Lt(column, date);
                                break;
                            case ">eq":
                                filter = Builders<T>.Filter.Gte(column, date);
                                break;
                            case "<eq":
                                filter = Builders<T>.Filter.Lte(column, date);
                                break;
                            default:
                                break;
                        }
                    }
                    else if (item.ColumnType == "bool")
                    {
                        bool value = Convert.ToBoolean(Convert.ToInt32(item.Keyword));
                        
                        var column = new StringFieldDefinition<T, BsonBoolean>(item.Column);
                        filter = Builders<T>.Filter.Eq(column, value);
                    }
                    else if (item.ColumnType == "long")
                    {
                        long value = Convert.ToInt64(item.Keyword);

                        var column = new StringFieldDefinition<T, BsonInt64>(item.Column);
                        switch (item.Type)
                        {
                            case "eq":
                                filter = Builders<T>.Filter.Eq(column, value);
                                break;
                            case ">":
                                filter = Builders<T>.Filter.Gt(column, value);
                                break;
                            case "<":
                                filter = Builders<T>.Filter.Lt(column, value);
                                break;
                            case ">eq":
                                filter = Builders<T>.Filter.Gte(column, value);
                                break;
                            case "<eq":
                                filter = Builders<T>.Filter.Lte(column, value);
                                break;
                            default:
                                break;
                        }
                    }
                    else if (item.ColumnType == "int")
                    {
                        int value = Convert.ToInt32(item.Keyword);

                        var column = new StringFieldDefinition<T, BsonInt32>(item.Column);
                        switch (item.Type)
                        {
                            case "eq":
                                filter = Builders<T>.Filter.Eq(column, value);
                                break;
                            case ">":
                                filter = Builders<T>.Filter.Gt(column, value);
                                break;
                            case "<":
                                filter = Builders<T>.Filter.Lt(column, value);
                                break;
                            case ">eq":
                                filter = Builders<T>.Filter.Gte(column, value);
                                break;
                            case "<eq":
                                filter = Builders<T>.Filter.Lte(column, value);
                                break;
                            default:
                                break;
                        }
                    }
                    else
                    {
                        var column = new StringFieldDefinition<T, BsonString>(item.Column);
                        switch (item.Type)
                        {
                            case "eq":
                                filter = Builders<T>.Filter.Eq(column, item.Keyword);
                                break;
                            case "%a%":
                                filter = Builders<T>.Filter.Regex(column, new BsonRegularExpression(new Regex(item.Keyword, RegexOptions.IgnoreCase)));
                                break;
                            case "a%":
                                filter = Builders<T>.Filter.Regex(column, new BsonRegularExpression(new Regex($"^{item.Keyword}", RegexOptions.IgnoreCase)));
                                break;
                            case "%a":
                                filter = Builders<T>.Filter.Regex(column, new BsonRegularExpression(new Regex($"{item.Keyword}$", RegexOptions.IgnoreCase)));
                                break;
                            case ">":
                                filter = Builders<T>.Filter.Gt(column, item.Keyword);
                                break;
                            case "<":
                                filter = Builders<T>.Filter.Lt(column, item.Keyword);
                                break;
                            case ">eq":
                                filter = Builders<T>.Filter.Gte(column, item.Keyword);
                                break;
                            case "<eq":
                                filter = Builders<T>.Filter.Lte(column, item.Keyword);
                                break;
                            default:
                                break;
                        }
                    }

                    var c = new StringFieldDefinition<T>(item.Column);

                    if (item.Glue != "initial")
                        if (item.Glue == "and")
                            result &= filter;
                        else
                            result |= filter;
                }
            }
            return result;
        }
    }
}
