using MES.Application.Interfaces;
using MES.Application.Library.Enums;
using MES.Domain.Interfaces.Helpers;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using X.PagedList;

namespace MES.Application.Services
{
    public class AdvancedSearchService : IAdvancedSearchService
    {
        private readonly IAdvancedSearch _advancedSearch;

        public AdvancedSearchService(IAdvancedSearch advancedSearch)
        {
            _advancedSearch = advancedSearch;
        }

        public string MakeSearchString(AdvancedSearchGlue glue, string conditionType, string columnType, SystemModelPropertyRelationType columnRelationType, string column, bool status, string type, string keyword)
        {
            return _advancedSearch.MakeSearchString(glue, conditionType, columnType, columnRelationType, column, status, type, keyword);
        }

        public PagedListRequestModel ProccessRequest(PagedListRequestModel request, string defaultSortColumn, string defaultSortType)
        {
            return _advancedSearch.ProccessRequest(request, defaultSortColumn, defaultSortType);
        }

        public string MakeQuery<Model>(string input, string tableName)
        {
            return _advancedSearch.MakeQuery<Model>(input, tableName);
        }
        public Expression MakeExpression<Model>(PagedListRequestModel requestModel)
        {
            requestModel = _advancedSearch.ProccessRequest(requestModel, "Key", "desc");
            return _advancedSearch.MakeExpression<Model>(requestModel, "", "");
        }
        public string MakeWhereCondition(string input, string tableName)
        {
            return _advancedSearch.MakeWhereCondition(input, tableName);
        }

        public string MakeWhereCondition(string input, string tableName, List<(string EnumName, int Index)> enumList)
        {
            return _advancedSearch.MakeWhereCondition(input, tableName, enumList);
        }
    }
}
