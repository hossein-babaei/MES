using MES.Infra.Data.MongoClient.SearchModels;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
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
        //public FilterDefinition<T> GetFilters2<T>(string column)
        //{
        //    var c = new StringFieldDefinition<T, BsonString>(column);
        //    return Builders<T>.Filter.Eq<BsonString>(c, "1004");

        //}

        //public FilterDefinition<T> GetFilters3<T>(string column)
        //{
        //    var c = new StringFieldDefinition<T, BsonDateTime>("UtcTimeStamp");
        //    BsonDocument filter = new();

        //    filter.Add("$expr", new BsonDocument()
        //            .Add("$regexMatch", new BsonDocument()
        //                    .Add("input", new BsonDocument()
        //                            .Add("$toString", "$UtcTimeStamp")
        //                    )
        //                    .Add("regex", new BsonRegularExpression("679Z$"))
        //            )
        //    );

        //    return filter;
        //}

        public static List<BsonDocument> GetManyRelationFilter(string inputData, string modelName)
        {
            var result = new List<BsonDocument>();

            var data = JsonConvert.DeserializeObject<List<SearchDataModel>>(inputData);

            foreach (var item in data.Where(a => a.ColumnRelationType == Application.Library.Enums.SystemModelPropertyRelationType.Many))
            {
                string referenceTable = "SystemSubModule";
                string referenceColumn = "SubModuleId";
                string parentTable = "SystemFunction";
                string parentColumn = "SubModuleId";
                string systemModelPropertyName = "SystemFunctions";
                List<string> modelProperties = new()
                {
                    "Code",
                    "ModuleId",
                    "Name",
                    "Note",
                    "RowId",
                    "ShortName",
                    "SubModuleId",
                    "RowVersion"
                };

                //Information in the above must be taken from SystemModelRelation with modelName and dbType

                result.Add(new BsonDocument()
                        .Add("from", parentTable)
                        .Add("localField", referenceColumn)
                        .Add("foreignField", parentColumn)
                        .Add("as", systemModelPropertyName));

                var existsBsonDocument = new BsonDocument()
                    .Add("$exists", true);

                var inBsonDocument = new BsonDocument()
                    .Add("$in", $"[{string.Join(',', item.Keyword.Split("||", StringSplitOptions.RemoveEmptyEntries))}]");

                result.Add(new BsonDocument()
                    .Add($"{systemModelPropertyName}.{parentColumn}", existsBsonDocument)
                    .Add($"{systemModelPropertyName}.{referenceColumn}", inBsonDocument));

                var projectBsonDocument = new BsonDocument().Add("_id", true);
                foreach (var prop in modelProperties)
                    projectBsonDocument.Add(prop, true);
            }
            return result;
        }

        //public static string GetFiltersWithoutManyRelationString(string inputData)
        //{
        //    var data = JsonConvert.DeserializeObject<List<SearchDataModel>>(inputData);
        //    foreach (var item in data.Where(a => a.ColumnRelationType != Application.Library.Enums.SystemModelPropertyRelationType.Many))
        //    {
        //        bool ignoreFollowing = false;
        //        if (item.ColumnType == "DateTime")
        //        {
        //            if (item.Month == 0)
        //            {
        //                var startDate = DateTime.Parse($"{item.Year}/1/1");
        //                var endDate = new DateTime();
        //                var endDay = "30";
        //                bool isValid = false;
        //                while (!isValid)
        //                    try
        //                    {
        //                        endDate = DateTime.Parse($"{item.Year}/12/{endDay}");
        //                        isValid = true;
        //                    }
        //                    catch (FormatException)
        //                    {
        //                        endDay = (Convert.ToInt32(endDay) - 1).ToString();
        //                    }

        //                if (item.Status == 0)
        //                {
        //                    if (item.Glue == "or")
        //                        result |= Builders<T>.Filter.Lt(column, startDate) | Builders<T>.Filter.Gt(column, endDate);
        //                    else if (item.Glue == "and")
        //                        result &= Builders<T>.Filter.Lt(column, startDate) | Builders<T>.Filter.Gt(column, endDate);
        //                }
        //                else
        //                {
        //                    if (item.Glue == "or")
        //                        result |= Builders<T>.Filter.Gte(column, startDate) & Builders<T>.Filter.Lte(column, endDate);
        //                    else if (item.Glue == "and")
        //                        result &= Builders<T>.Filter.Gte(column, startDate) & Builders<T>.Filter.Lte(column, endDate);
        //                }
        //                ignoreFollowing = true;
        //            }
        //            else if (item.Month > 0 && item.Day == 0)
        //            {
        //                var startDate = DateTime.Parse($"{item.Year}/{item.Month}/1");
        //                var endDate = new DateTime();
        //                var endDay = "31";
        //                bool isValid = false;
        //                while (!isValid)
        //                    try
        //                    {
        //                        endDate = DateTime.Parse($"{item.Year}/{item.Month}/{endDay}");
        //                        isValid = true;
        //                    }
        //                    catch (FormatException)
        //                    {
        //                        endDay = (Convert.ToInt32(endDay) - 1).ToString();
        //                    }

        //                if (item.Status == 0)
        //                {
        //                    if (item.Glue == "or")
        //                        result |= Builders<T>.Filter.Lt(column, startDate) | Builders<T>.Filter.Gt(column, endDate);
        //                    else if (item.Glue == "and")
        //                        result &= Builders<T>.Filter.Lt(column, startDate) | Builders<T>.Filter.Gt(column, endDate);
        //                }
        //                else
        //                {
        //                    if (item.Glue == "or")
        //                        result |= Builders<T>.Filter.Gte(column, startDate) & Builders<T>.Filter.Lte(column, endDate);
        //                    else if (item.Glue == "and")
        //                        result &= Builders<T>.Filter.Gte(column, startDate) & Builders<T>.Filter.Lte(column, endDate);
        //                }
        //                ignoreFollowing = true;
        //            }
        //        }
        //        if (!ignoreFollowing)
        //        {
        //            FilterDefinition<T> filter = FilterDefinition<T>.Empty;
        //            if (item.ColumnType == "DateTime")
        //            {
        //                var column = new StringFieldDefinition<T, BsonDateTime>(item.Column);

        //                var date = new DateTime();
        //                bool isValid = false;
        //                while (!isValid)
        //                    try
        //                    {
        //                        date = DateTime.Parse($"{item.Year}/{item.Month}/{item.Day}");
        //                        isValid = true;
        //                    }
        //                    catch (FormatException)
        //                    {
        //                        item.Day--;
        //                    }

        //                filter = item.Type switch
        //                {
        //                    "eq" => Builders<T>.Filter.Eq(column, date),
        //                    ">" => Builders<T>.Filter.Gt(column, date),
        //                    "<" => Builders<T>.Filter.Lt(column, date),
        //                    ">eq" => Builders<T>.Filter.Gte(column, date),
        //                    "<eq" => Builders<T>.Filter.Lte(column, date),
        //                    _ => Builders<T>.Filter.Eq(column, date)
        //                };
        //            }
        //            else if (item.ColumnType == "bool")
        //            {
        //                bool value = Convert.ToBoolean(Convert.ToInt32(item.Keyword));

        //                var column = new StringFieldDefinition<T, BsonBoolean>(item.Column);
        //                filter = Builders<T>.Filter.Eq(column, value);
        //            }
        //            else if (item.ColumnType == "long" || item.ColumnRelationType == Application.Library.Enums.SystemModelPropertyRelationType.One)
        //            {
        //                var values = item.Keyword.Split("||", StringSplitOptions.RemoveEmptyEntries);
        //                for (int i = 0; i < values.Length; i++)
        //                {
        //                    long value = Convert.ToInt64(values[i]);

        //                    var column = new StringFieldDefinition<T, BsonInt64>(item.Column);
        //                    var longFilter = item.Type switch
        //                    {
        //                        "eq" => Builders<T>.Filter.Eq(column, value),
        //                        ">" => Builders<T>.Filter.Gt(column, value),
        //                        "<" => Builders<T>.Filter.Lt(column, value),
        //                        ">eq" => Builders<T>.Filter.Gte(column, value),
        //                        "<eq" => Builders<T>.Filter.Lte(column, value),
        //                        _ => Builders<T>.Filter.Eq(column, value)
        //                    };

        //                    if (i == 0)
        //                        filter = longFilter;
        //                    else
        //                        filter |= longFilter;
        //                }
        //            }
        //            else if (item.ColumnType == "int")
        //            {
        //                var values = item.Keyword.Split("||", StringSplitOptions.RemoveEmptyEntries);
        //                for (int i = 0; i < values.Length; i++)
        //                {
        //                    int value = Convert.ToInt32(values[i]);

        //                    var column = new StringFieldDefinition<T, BsonInt32>(item.Column);
        //                    var intFilters = item.Type switch
        //                    {
        //                        "eq" => Builders<T>.Filter.Eq(column, value),
        //                        ">" => Builders<T>.Filter.Gt(column, value),
        //                        "<" => Builders<T>.Filter.Lt(column, value),
        //                        ">eq" => Builders<T>.Filter.Gte(column, value),
        //                        "<eq" => Builders<T>.Filter.Lte(column, value),
        //                        _ => Builders<T>.Filter.Eq(column, value)
        //                    };

        //                    if (i == 0)
        //                        filter = intFilters;
        //                    else
        //                        filter |= intFilters;
        //                }
        //            }
        //            else
        //            {
        //                var values = item.Keyword.Split("||", StringSplitOptions.RemoveEmptyEntries);
        //                for (int i = 0; i < values.Length; i++)
        //                {
        //                    var column = new StringFieldDefinition<T, BsonString>(item.Column);
        //                    var longFilter = item.Type switch
        //                    {
        //                        "eq" => Builders<T>.Filter.Eq(column, item.Keyword),
        //                        "%a%" => Builders<T>.Filter.Regex(column, new BsonRegularExpression(new Regex(item.Keyword, RegexOptions.IgnoreCase))),
        //                        "a%" => Builders<T>.Filter.Regex(column, new BsonRegularExpression(new Regex($"^{item.Keyword}", RegexOptions.IgnoreCase))),
        //                        "%a" => Builders<T>.Filter.Regex(column, new BsonRegularExpression(new Regex($"{item.Keyword}$", RegexOptions.IgnoreCase))),
        //                        ">" => Builders<T>.Filter.Gt(column, item.Keyword),
        //                        "<" => Builders<T>.Filter.Lt(column, item.Keyword),
        //                        ">eq" => Builders<T>.Filter.Gte(column, item.Keyword),
        //                        "<eq" => Builders<T>.Filter.Lte(column, item.Keyword),
        //                        _ => Builders<T>.Filter.Eq(column, item.Keyword)
        //                    };

        //                    if (i == 0)
        //                        filter = longFilter;
        //                    else
        //                        filter |= longFilter;
        //                }
        //            }

        //            if (item.Glue != "initial")
        //                if (item.Glue == "and")
        //                    result &= filter;
        //                else
        //                    result |= filter;
        //            else
        //                result = filter;
        //        }
        //    }
        //}

        public static BsonDocument GetFiltersWithoutManyRelation<T>(string inputData)
        {
            var result = Builders<T>.Filter.Empty;

            var data = JsonConvert.DeserializeObject<List<SearchDataModel>>(inputData);

            foreach (var item in data.Where(a => a.ColumnRelationType != Application.Library.Enums.SystemModelPropertyRelationType.Many))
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
                                result = result |  Builders<T>.Filter.Lt(column, startDate) | Builders<T>.Filter.Gt(column, endDate);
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
                    var filter = Builders<T>.Filter.Empty;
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

                        filter = item.Type switch
                        {
                            "eq" => Builders<T>.Filter.Eq(column, date),
                            ">" => Builders<T>.Filter.Gt(column, date),
                            "<" => Builders<T>.Filter.Lt(column, date),
                            ">eq" => Builders<T>.Filter.Gte(column, date),
                            "<eq" => Builders<T>.Filter.Lte(column, date),
                            _ => Builders<T>.Filter.Eq(column, date)
                        };
                    }
                    else if (item.ColumnType == "bool")
                    {
                        bool value = Convert.ToBoolean(Convert.ToInt32(item.Keyword));

                        var column = new StringFieldDefinition<T, BsonBoolean>(item.Column);
                        filter = Builders<T>.Filter.Eq(column, value);
                    }
                    else if (item.ColumnType == "long" || item.ColumnRelationType == Application.Library.Enums.SystemModelPropertyRelationType.One)
                    {
                        var values = item.Keyword.Split("||", StringSplitOptions.RemoveEmptyEntries);
                        for (int i = 0; i < values.Length; i++)
                        {
                            long value = Convert.ToInt64(values[i]);

                            var column = new StringFieldDefinition<T, BsonInt64>(item.Column);
                            var longFilter = item.Type switch
                            {
                                "eq" => Builders<T>.Filter.Eq(column, value),
                                ">" => Builders<T>.Filter.Gt(column, value),
                                "<" => Builders<T>.Filter.Lt(column, value),
                                ">eq" => Builders<T>.Filter.Gte(column, value),
                                "<eq" => Builders<T>.Filter.Lte(column, value),
                                _ => Builders<T>.Filter.Eq(column, value)
                            };

                            if (i == 0)
                                filter = longFilter;
                            else
                                filter |= longFilter;
                        }
                    }
                    else if (item.ColumnType == "int")
                    {
                        var values = item.Keyword.Split("||", StringSplitOptions.RemoveEmptyEntries);
                        for (int i = 0; i < values.Length; i++)
                        {
                            int value = Convert.ToInt32(values[i]);

                            var column = new StringFieldDefinition<T, BsonInt32>(item.Column);
                            var intFilters = item.Type switch
                            {
                                "eq" => Builders<T>.Filter.Eq(column, value),
                                ">" => Builders<T>.Filter.Gt(column, value),
                                "<" => Builders<T>.Filter.Lt(column, value),
                                ">eq" => Builders<T>.Filter.Gte(column, value),
                                "<eq" => Builders<T>.Filter.Lte(column, value),
                                _ => Builders<T>.Filter.Eq(column, value)
                            };

                            if (i == 0)
                                filter = intFilters;
                            else
                                filter |= intFilters;
                        }
                    }
                    else
                    {
                        var values = item.Keyword.Split("||", StringSplitOptions.RemoveEmptyEntries);
                        for (int i = 0; i < values.Length; i++)
                        {
                            var column = new StringFieldDefinition<T, BsonString>(item.Column);
                            var longFilter = item.Type switch
                            {
                                "eq" => Builders<T>.Filter.Eq(column, item.Keyword),
                                "%a%" => Builders<T>.Filter.Regex(column, new BsonRegularExpression(new Regex(item.Keyword, RegexOptions.IgnoreCase))),
                                "a%" => Builders<T>.Filter.Regex(column, new BsonRegularExpression(new Regex($"^{item.Keyword}", RegexOptions.IgnoreCase))),
                                "%a" => Builders<T>.Filter.Regex(column, new BsonRegularExpression(new Regex($"{item.Keyword}$", RegexOptions.IgnoreCase))),
                                ">" => Builders<T>.Filter.Gt(column, item.Keyword),
                                "<" => Builders<T>.Filter.Lt(column, item.Keyword),
                                ">eq" => Builders<T>.Filter.Gte(column, item.Keyword),
                                "<eq" => Builders<T>.Filter.Lte(column, item.Keyword),
                                _ => Builders<T>.Filter.Eq(column, item.Keyword)
                            };

                            if (i == 0)
                                filter = longFilter;
                            else
                                filter |= longFilter;
                        }
                    }

                    if (item.Glue != "initial")
                        if (item.Glue == "and")
                            result &= filter;
                        else
                            result |= filter;
                    else
                        result = filter;
                }
            }
            return result.ToBsonDocument();
        }

    }
}
