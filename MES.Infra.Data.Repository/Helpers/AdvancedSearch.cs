using MES.Application.Library.Enums;
using MES.Application.Library.Extenstions;
using MES.Application.Library.Models;
using MES.Application.Library.StaticContents;
using MES.Domain.Interfaces.Helpers;
using MES.Infra.Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using X.PagedList;
using MES.Application.Library.ExpressionBuilder;

namespace MES.Infra.Data.Repository.Helpers
{
    public class AdvancedSearch : IAdvancedSearch
    {
        private readonly ApplicationDbContext db;
        private readonly IDistributedCache _distributedCache;

        public AdvancedSearch(ApplicationDbContext dbContext, IDistributedCache distributedCache)
        {
            db = dbContext;
            _distributedCache = distributedCache;
        }

        #region Global Search
        public PagedListRequestModel ProccessRequest(PagedListRequestModel request, string defaultSortColumn, string defaultSortType)
        {
            request.PageNumber ??= 1;
            request.PageSize ??= PagedListDefaults.GetPageSize();
            request.SortBy = string.IsNullOrWhiteSpace(request.SortBy) || request.SortBy.Equals("reset") ? defaultSortColumn : request.SortBy;
            request.SortType = string.IsNullOrWhiteSpace(request.SortType) || request.SortBy.Equals(defaultSortColumn) ? defaultSortType : request.SortType;

            return request;
        }
        public Expression<Func<Model, bool>> MakeExpression<Model>(PagedListRequestModel requestModel, string defaultSortColumn, string defaultSortType)
        {
            requestModel = ProccessRequest(requestModel, defaultSortColumn, defaultSortType);
            ParameterExpression parameterExpression = Expression.Parameter(typeof(Model), typeof(Model).Name);

            string systemModelCache = _distributedCache.GetString(DistributedCacheIds.SystemModels.ToString());
            var systemModels = JsonConvert.DeserializeObject<List<SystemModelWithPropetiesForCacheModel>>(systemModelCache);
            Expression result = Expression.Equal(Expression.Constant("1"), Expression.Constant("1"));

            if (!string.IsNullOrWhiteSpace(requestModel.Input))
                result = CreateExpressionTree<Model>(systemModels, JsonConvert.DeserializeObject<ContainerNodeModel>(requestModel.Input), parameterExpression);

            return Expression.Lambda<Func<Model, bool>>(result, parameterExpression);
        }


        private Expression CreateExpressionTree<Model>(List<SystemModelWithPropetiesForCacheModel> systemModels, ContainerNodeModel searchInputModel, ParameterExpression parameterExpression)
        {
            Expression result = null;
            Expression itemResult = null;


            var @operator = ExpressionOperatorComparer.Contains;
            var AndOrCondition = searchInputModel.Glue;

            foreach (var searchItemModel in searchInputModel.Items)
            {
                @operator = SetOperator(@operator, searchItemModel);

                if (searchItemModel.RelationType == SystemModelPropertyRelationType.Many)
                    itemResult = ExpressionBuilder.BuildPredicate<Model>(systemModels, parameterExpression, @operator, searchItemModel.Keyword, searchItemModel.RelationType, searchItemModel.ColumnType, false, searchItemModel.Column, "Id");
                else
                    itemResult = ExpressionBuilder.BuildPredicate<Model>(systemModels, parameterExpression, @operator, searchItemModel.Keyword, searchItemModel.RelationType, searchItemModel.ColumnType, false, searchItemModel.Column);

                if (AndOrCondition.Equals(String.Empty))
                    return itemResult;

                else if (AndOrCondition.ToLower().Equals("and"))
                    result = result is null ? itemResult : Expression.And(result, itemResult);

                else if (AndOrCondition.ToLower().Equals("or"))
                    result = result is null ? itemResult : Expression.Or(result, itemResult);
            }

            foreach (var searchContainerModel in searchInputModel.Containers)
            {
                itemResult = CreateExpressionTree<Model>(systemModels, searchContainerModel, parameterExpression);

                if (AndOrCondition.ToLower().Equals("and"))
                    result = result is null ? itemResult : Expression.And(result, itemResult);

                else if (AndOrCondition.ToLower().Equals("or"))
                    result = result is null ? itemResult : Expression.Or(result, itemResult);
            }

            return result;
        }

        private static ExpressionOperatorComparer SetOperator(ExpressionOperatorComparer @operator, ItemsModel searchItemModel)
        {
            switch (searchItemModel.Operator)
            {
                case "%a%":
                    @operator = ExpressionOperatorComparer.Contains;
                    break;
                case "a%":
                    @operator = ExpressionOperatorComparer.EndsWith;
                    break;
                case "%a":
                    @operator = ExpressionOperatorComparer.EndsWith;
                    break;
                case "eq":
                case "=":
                    @operator = ExpressionOperatorComparer.Equals;
                    break;
                case ">":
                    @operator = ExpressionOperatorComparer.GreaterThan;
                    break;
                case "<":
                    @operator = ExpressionOperatorComparer.LessThan;
                    break;
                case ">eq":
                    @operator = ExpressionOperatorComparer.GreaterThanOrEqual;
                    break;
                case "<eq":
                    @operator = ExpressionOperatorComparer.LessThanOrEqual;
                    break;
                case null:
                    @operator = ExpressionOperatorComparer.IsNullOrWhiteSpace;
                    break;
                default:
                    break;
            }

            return @operator;
        }
        #endregion

        public string MakeSearchString(AdvancedSearchGlue glue, string conditionType, string columnType, SystemModelPropertyRelationType columnRelationType, string column, bool status, string type, string keyword)
        => $"Glue={glue.ToString().ToLower()}&ConditionType={conditionType}&ColumnType={columnType}&ColumnRelationType={columnRelationType}&Column={column}&Status={Convert.ToInt32(status)}&type={type}&keyword={keyword}";

        public string MakeQuery<Model>(string input, string tableName)
        {
            string query = "";
            return query;
            //var inputObj = JsonConvert.DeserializeObject<SearchInputModel>(input);
            //ParameterExpression parameterExpression = Expression.Parameter(typeof(Model), typeof(Model).Name);
            //return CreateExpressionTree<Model>(inputObj, parameterExpression).ToString();


            //if (input != null)
            //{
            //    query = $"Select * From {tableName} With(NoLock)";

            //    if (input.Length > 0)
            //    {
            //        query += " Where ";

            //        foreach (var item in input)
            //        {
            //            string decodedItem = HttpUtility.UrlDecode(item);
            //            var itemArray = decodedItem.Split('&');

            //            string glue = itemArray[0].Split('=')[1];
            //            string columnType = itemArray[2].Split('=')[1];
            //            string columnRelType = itemArray[3].Split('=')[1];
            //            string tableColumn = itemArray[4].Split('=')[1];
            //            int status = Convert.ToInt32(itemArray[5].Split('=')[1]);
            //            string type = itemArray[6].Split('=')[1];


            //            if (!item.Equals(input[0]))
            //                query += $" {glue} ";


            //            string keyword = "";
            //            bool ignoreFollowing = false;
            //            if (columnType.Equals("DateTime"))
            //            {
            //                string year = itemArray[7].Split('=')[1];
            //                string month = itemArray[8].Split('=')[1];
            //                string day = itemArray[9].Split('=')[1];

            //                if (month == "0")
            //                {
            //                    ignoreFollowing = true;

            //                    var startDate = DateTime.Parse($"{year}/1/1");
            //                    var endDate = new DateTime();
            //                    var endDay = "30";
            //                    bool isValid = false;
            //                    while (!isValid)
            //                        try
            //                        {
            //                            endDate = DateTime.Parse($"{year}/12/{endDay}");
            //                            isValid = true;
            //                        }
            //                        catch (FormatException)
            //                        {
            //                            endDay = (Convert.ToInt32(endDay) - 1).ToString();
            //                        }

            //                    if (status == 0)
            //                        query += $"(Not ({tableColumn}>='{startDate.Year}-{startDate.Month}-{startDate.Day}' And {tableColumn}<='{endDate.Year}-{endDate.Month}-{endDate.Day}'))";
            //                    else
            //                        query += $"({tableColumn}>='{startDate.Year}-{startDate.Month}-{startDate.Day}' And {tableColumn}<='{endDate.Year}-{endDate.Month}-{endDate.Day}')";
            //                }
            //                else if (month != "0" && day == "0")
            //                {
            //                    ignoreFollowing = true;
            //                    var startDate = DateTime.Parse($"{year}/{month}/1");
            //                    var endDate = new DateTime();
            //                    var endDay = "31";
            //                    bool isValid = false;
            //                    while (!isValid)
            //                        try
            //                        {
            //                            endDate = DateTime.Parse($"{year}/{month}/{endDay}");
            //                            isValid = true;
            //                        }
            //                        catch (FormatException)
            //                        {
            //                            endDay = (Convert.ToInt32(endDay) - 1).ToString();
            //                        }

            //                    if (status == 0)
            //                        query += $"(Not ({tableColumn}>='{startDate.Year}-{startDate.Month}-{startDate.Day}' And {tableColumn}<='{endDate.Year}-{endDate.Month}-{endDate.Day}'))";
            //                    else
            //                        query += $"({tableColumn}>='{startDate.Year}-{startDate.Month}-{startDate.Day}' And {tableColumn}<='{endDate.Year}-{endDate.Month}-{endDate.Day}')";
            //                }
            //                else
            //                {
            //                    var date = new DateTime();
            //                    bool isValid = false;
            //                    while (!isValid)
            //                        try
            //                        {
            //                            date = DateTime.Parse($"{year}/{month}/{day}");
            //                            isValid = true;
            //                        }
            //                        catch (FormatException)
            //                        {
            //                            day = (Convert.ToInt32(day) - 1).ToString();
            //                        }
            //                    keyword = $"{date.Year}-{date.Month}-{date.Day}";
            //                }
            //            }
            //            else
            //                keyword = itemArray[7].Split('=')[1];

            //            if (!ignoreFollowing)
            //            {
            //                if (columnRelType.Equals(SystemModelPropertyRelationType.Many.ToString()))
            //                {
            //                    var relatedTable = columnType.Replace("ICollection<", "").Replace("List<", "").Replace(">", "");

            //                    string subQuery = "";
            //                    var values = keyword.Split("||", StringSplitOptions.RemoveEmptyEntries);

            //                    if (values.Length == 1)
            //                        subQuery += $"({MakeDecision(status, type, "Id", values[0])})";
            //                    else
            //                    {
            //                        for (int i = 0; i < values.Length; i++)
            //                        {
            //                            if (i == values.Length - 1)
            //                                subQuery += $"{MakeDecision(status, type, "Id", values[i])})";
            //                            else if (i == 0)
            //                                subQuery += $"({MakeDecision(status, type, "Id", values[i])} Or ";
            //                            else
            //                                subQuery += $"{MakeDecision(status, type, "Id", values[i])} Or ";
            //                        }
            //                    }

            //                    query += $"{tableName}.Id in (select {relatedTable}.{tableColumn.Split("_")[1]} From {relatedTable} Where ({subQuery}))";

            //                    ignoreFollowing = true;
            //                }
            //                else if (columnRelType.Equals(SystemModelPropertyRelationType.One.ToString()))
            //                {
            //                    List<string> tableNames = new()
            //                    {
            //                        tableName,
            //                        columnType
            //                    };

            //                    var relatedTables = db.SystemModel.AsNoTracking().Where(a => tableNames.Contains(a.Name)).Select(a => new { a.Name, a.Namespace }).ToList();
            //                    var foreignKey = EntityFrameworkExtensions.GetRelationKey(db,
            //                        relatedTables.Where(a => a.Name.Equals(columnType)).Select(a => $"{a.Namespace}.{a.Name}").Single(),
            //                        relatedTables.Where(a => a.Name.Equals(tableName)).Select(a => $"{a.Namespace}.{a.Name}").Single());

            //                    var values = keyword.Split("||", StringSplitOptions.RemoveEmptyEntries);

            //                    if (values.Length == 1)
            //                        //it can be like this
            //                        //query += $"{foreignKey}={values[0]}";
            //                        query += $"({MakeDecision(status, type, foreignKey, values[0])})";
            //                    else
            //                    {
            //                        //it can be like this
            //                        //query += $"{foreignKey} IN ({string.Join(',', values)})";

            //                        string queryExt = "";
            //                        for (int i = 0; i < values.Length; i++)
            //                        {
            //                            if (i == values.Length - 1)
            //                                queryExt += $"{MakeDecision(status, type, foreignKey, values[i])})";
            //                            else if (i == 0)
            //                                queryExt += $"({MakeDecision(status, type, foreignKey, values[i])} Or ";
            //                            else
            //                                queryExt += $"{MakeDecision(status, type, foreignKey, values[i])} Or ";
            //                        }

            //                        query += queryExt;
            //                    }
            //                }
            //                else
            //                {
            //                    var values = keyword.Split("||", StringSplitOptions.RemoveEmptyEntries);

            //                    if (values.Length == 1)
            //                        query += MakeDecision(status, type, tableColumn, keyword);
            //                    else
            //                    {
            //                        string queryExt = "";
            //                        for (int i = 0; i < values.Length; i++)
            //                        {
            //                            if (i == values.Length - 1)
            //                                queryExt += $"{MakeDecision(status, type, tableColumn, values[i])})";
            //                            else if (i == 0)
            //                                queryExt += $"({MakeDecision(status, type, tableColumn, values[i])} Or ";
            //                            else
            //                                queryExt += $"{MakeDecision(status, type, tableColumn, values[i])} Or ";
            //                        }

            //                        query += queryExt;
            //                    }
            //                }
            //            }
            //        }
            //    }
            //}

            return query;
        }

        private static string MakeDecision(int status, string type, string tableColumn, string keyword)
        {
            string query = "";

            if (tableColumn.Equals("Key"))
                tableColumn = "[Key]";

            if (status == 0)
            {
                query += type switch
                {
                    "%a%" => $"{tableColumn} not like N'%{keyword}%'",
                    "a%" => $"{tableColumn} not like N'{keyword}%'",
                    "%a" => $"{tableColumn} not like N'%{keyword}'",
                    "eq" => $"{tableColumn}!='{keyword}'",
                    ">" => $"not {tableColumn}>'{keyword}'",
                    "<" => $"not {tableColumn}<'{keyword}'",
                    ">eq" => $"not {tableColumn}>='{keyword}'",
                    "<eq" => $"not {tableColumn}<='{keyword}'",
                    _ => $"{tableColumn}!='{keyword}'",
                };
            }
            else
            {
                query += type switch
                {
                    "%a%" => $"{tableColumn} like N'%{keyword}%'",
                    "a%" => $"{tableColumn} like N'{keyword}%'",
                    "%a" => $"{tableColumn} like N'%{keyword}'",
                    "eq" => $"{tableColumn}='{keyword}'",
                    ">" => $"{tableColumn}>'{keyword}'",
                    "<" => $"{tableColumn}<'{keyword}'",
                    ">eq" => $"{tableColumn}>='{keyword}'",
                    "<eq" => $"{tableColumn}<='{keyword}'",
                    _ => $"{tableColumn}='{keyword}'",
                };
            }

            return query;
        }

        public string MakeWhereCondition(string input, string tableName)
        {
            return MakeWhereCondition(input, tableName, new List<(string EnumName, int Index)>());
        }

        /// <summary>
        /// Making where condition as string
        /// </summary>
        /// <param name="input">search parameters as query string</param>
        /// <param name="tableName">name of table or view model</param>
        /// <param name="enumList">list of enums and index of them from paramArray. used for enumlist where condition</param>
        /// <returns>String that conatins where</returns>
        public string MakeWhereCondition(string input, string tableName, List<(string EnumName, int Index)> enumList)
        {
            string where = "";


            //if (input != null)
            //{
            //    if (input.Length > 0)
            //    {
            //        foreach (var item in input)
            //        {
            //            string decodedItem = HttpUtility.UrlDecode(item);
            //            var itemArray = decodedItem.Split('&');

            //            string glue = itemArray[0].Split('=')[1];
            //            string columnType = itemArray[2].Split('=')[1];
            //            string columnRelType = itemArray[3].Split('=')[1];
            //            string tableColumn = itemArray[4].Split('=')[1];
            //            int status = Convert.ToInt32(itemArray[5].Split('=')[1]);
            //            string type = itemArray[6].Split('=')[1];

            //            if (columnRelType.Equals(SystemModelPropertyRelationType.Many.ToString()))
            //                continue;


            //            if (!item.Equals(input[0]))
            //                where += $" {glue} ";


            //            string keyword = "";
            //            bool ignoreFollowing = false;
            //            if (columnType.Equals("DateTime"))
            //            {
            //                string year = itemArray[7].Split('=')[1];
            //                string month = itemArray[8].Split('=')[1];
            //                string day = itemArray[9].Split('=')[1];

            //                if (month == "0")
            //                {
            //                    ignoreFollowing = true;

            //                    var startDate = DateTime.Parse($"{year}/1/1");
            //                    var endDate = new DateTime();
            //                    var endDay = "30";
            //                    bool isValid = false;
            //                    while (!isValid)
            //                        try
            //                        {
            //                            endDate = DateTime.Parse($"{year}/12/{endDay}");
            //                            isValid = true;
            //                        }
            //                        catch (FormatException)
            //                        {
            //                            endDay = (Convert.ToInt32(endDay) - 1).ToString();
            //                        }

            //                    if (status == 0)
            //                        where += $"(not ({tableColumn}.Date>=\"{startDate.Year}-{startDate.Month}-{startDate.Day}\" and {tableColumn}.Date<=\"{endDate.Year}-{endDate.Month}-{endDate.Day}\"))";
            //                    else
            //                        where += $"({tableColumn}.Date>=\"{startDate.Year}-{startDate.Month}-{startDate.Day}\" and {tableColumn}.Date<=\"{endDate.Year}-{endDate.Month}-{endDate.Day}\")";
            //                }
            //                else if (month != "0" && day == "0")
            //                {
            //                    ignoreFollowing = true;
            //                    var startDate = DateTime.Parse($"{year}/{month}/1");
            //                    var endDate = new DateTime();
            //                    var endDay = "31";
            //                    bool isValid = false;
            //                    while (!isValid)
            //                        try
            //                        {
            //                            endDate = DateTime.Parse($"{year}/{month}/{endDay}");
            //                            isValid = true;
            //                        }
            //                        catch (FormatException)
            //                        {
            //                            endDay = (Convert.ToInt32(endDay) - 1).ToString();
            //                        }

            //                    if (status == 0)
            //                        where += $"(not ({tableColumn}.Date>=\"{startDate.Year}-{startDate.Month}-{startDate.Day}\" and {tableColumn}.Date<=\"{endDate.Year}-{endDate.Month}-{endDate.Day}\"))";
            //                    else
            //                        where += $"({tableColumn}.Date>=\"{startDate.Year}-{startDate.Month}-{startDate.Day}\" and {tableColumn}.Date<=\"{endDate.Year}-{endDate.Month}-{endDate.Day}\")";
            //                }
            //                else
            //                {
            //                    var date = new DateTime();
            //                    bool isValid = false;
            //                    while (!isValid)
            //                        try
            //                        {
            //                            date = DateTime.Parse($"{year}/{month}/{day}");
            //                            isValid = true;
            //                        }
            //                        catch (FormatException)
            //                        {
            //                            day = (Convert.ToInt32(day) - 1).ToString();
            //                        }
            //                    keyword = $"{date.Year}-{date.Month}-{date.Day}";


            //                }
            //            }
            //            else
            //                keyword = itemArray[7].Split('=')[1];

            //            if (!ignoreFollowing)
            //            {
            //                if (columnRelType.Equals(SystemModelPropertyRelationType.One.ToString()))
            //                {
            //                    List<string> tableNames = new()
            //                    {
            //                        tableName,
            //                        columnType
            //                    };

            //                    string systemModelCache = _distributedCache.GetString(DistributedCacheIds.SystemModels.ToString());
            //                    var systemModels = JsonConvert.DeserializeObject<List<SystemModelWithPropetiesForCacheModel>>(systemModelCache);

            //                    var relatedTables = systemModels.Where(a => tableNames.Contains(a.Name)).Select(a => new { a.Name, a.Namespace }).ToList();
            //                    var foreignKey = EntityFrameworkExtensions.GetRelationKey(db,
            //                        relatedTables.Where(a => a.Name.Equals(columnType)).Select(a => $"{a.Namespace}.{a.Name}").Single(),
            //                        relatedTables.Where(a => a.Name.Equals(tableName)).Select(a => $"{a.Namespace}.{a.Name}").Single());

            //                    var values = keyword.Split("||", StringSplitOptions.RemoveEmptyEntries);

            //                    columnType = "long";

            //                    if (values.Length == 1)
            //                        where += $"({MakeDecisionForWhereExtention(status, type, foreignKey, values[0], columnType, enumList, _distributedCache)})";
            //                    else
            //                    {
            //                        string queryExt = "";
            //                        for (int i = 0; i < values.Length; i++)
            //                        {
            //                            if (i == values.Length - 1)
            //                                queryExt += $"{MakeDecisionForWhereExtention(status, type, foreignKey, values[i], columnType, enumList, _distributedCache)})";
            //                            else if (i == 0)
            //                                queryExt += $"({MakeDecisionForWhereExtention(status, type, foreignKey, values[i], columnType, enumList, _distributedCache)} or ";
            //                            else
            //                                queryExt += $"{MakeDecisionForWhereExtention(status, type, foreignKey, values[i], columnType, enumList, _distributedCache)} or ";
            //                        }

            //                        where += queryExt;
            //                    }
            //                }
            //                else
            //                {
            //                    var values = keyword.Split("||", StringSplitOptions.RemoveEmptyEntries);

            //                    if (values.Length == 1)
            //                        where += MakeDecisionForWhereExtention(status, type, tableColumn, keyword, columnType, enumList, _distributedCache);
            //                    else
            //                    {
            //                        string queryExt = "";
            //                        for (int i = 0; i < values.Length; i++)
            //                        {
            //                            if (i == values.Length - 1)
            //                                queryExt += $"{MakeDecisionForWhereExtention(status, type, tableColumn, values[i], columnType, enumList, _distributedCache)})";
            //                            else if (i == 0)
            //                                queryExt += $"({MakeDecisionForWhereExtention(status, type, tableColumn, values[i], columnType, enumList, _distributedCache)} or ";
            //                            else
            //                                queryExt += $"{MakeDecisionForWhereExtention(status, type, tableColumn, values[i], columnType, enumList, _distributedCache)} or ";
            //                        }

            //                        where += queryExt;
            //                    }
            //                }
            //            }
            //        }
            //    }
            //}

            return where;
        }

        private static string MakeDecisionForWhereExtention(int status, string type, string tableColumn, string keyword, string columnType, List<(string EnumName, int Index)> enumList, IDistributedCache distributedCache)
        {
            string condition = "";

            if (status == 0)
                condition += "!";

            if (columnType.Equals("long") || columnType.Equals("int") || columnType.Equals("byte"))
            {
                condition += type switch
                {
                    "eq" => $"{tableColumn} = {keyword}",
                    ">" => $"{tableColumn} > {keyword}",
                    "<" => $"{tableColumn} < {keyword}",
                    ">eq" => $"{tableColumn} >= {keyword}",
                    "<eq" => $"{tableColumn} <= {keyword}",
                    _ => $"{tableColumn} = {keyword}",
                };
            }
            else if (columnType.Equals("DateTime"))
            {
                condition += type switch
                {
                    "eq" => $"{tableColumn}.Date = \"{keyword}\"",
                    ">" => $"{tableColumn}.Date > \"{keyword}\"",
                    "<" => $"{tableColumn}.Date < \"{keyword}\"",
                    ">eq" => $"{tableColumn}.Date >= \"{keyword}\"",
                    "<eq" => $"{tableColumn}.Date <= \"{keyword}\"",
                    _ => $"{tableColumn}.Date = \"{keyword}\"",
                };
            }
            else if (columnType.Equals("bool"))
            {
                // not tested
                //bool key = Convert.ToBoolean(Convert.ToInt32(keyword));
                condition += tableColumn;
            }
            else if (columnType.Contains("|enumList"))
            {
                string enumName = columnType.Split('|')[0];
                int paramIndex = enumList.Where(a => a.EnumName.Equals(enumName)).Select(a => a.Index).FirstOrDefault();

                string enumCache = distributedCache.GetString(DistributedCacheIds.SystemEnums.ToString());
                var enums = JsonConvert.DeserializeObject<List<EnumWithValueCollectionModel>>(enumCache);
                string enumValName = enums.Where(a => a.Name.Equals(enumName)).Select(a => a.EnumValues.Where(b => b.EnumValValue.Equals(Convert.ToInt32(keyword))).Select(c => c.EnumValName).Single()).Single();

                condition += $"{tableColumn}.Contains(@{paramIndex}.{enumValName})";
            }
            else if (columnType.Contains("|enum"))
            {
                condition += $"{tableColumn} = {keyword}";
            }
            else
            {
                keyword = keyword.ToLower();
                condition += type switch
                {
                    "%a%" => $"{tableColumn}.ToLower().Contains(\"{keyword}\")",
                    "a%" => $"{tableColumn}.ToLower().StartsWith(\"{keyword}\")",
                    "%a" => $"{tableColumn}.ToLower().EndsWith(\"{keyword}\")",
                    "eq" => $"{tableColumn}.ToLower().Equals(\"{keyword}\")",
                    ">" => $"{tableColumn}.ToLower() > \"{keyword}\"",
                    "<" => $"{tableColumn}.ToLower() < \"{keyword}\"",
                    ">eq" => $"{tableColumn}.ToLower() >= \"{keyword}\"",
                    "<eq" => $"{tableColumn}.ToLower() <= \"{keyword}\"",
                    _ => $"{tableColumn}.ToLower().Equals(\"{keyword}\")",
                };
            }

            return condition;
        }


    }
}
