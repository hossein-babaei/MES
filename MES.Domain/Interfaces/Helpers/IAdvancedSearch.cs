using MES.Application.Library.Enums;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using X.PagedList;

namespace MES.Domain.Interfaces.Helpers
{
    public interface IAdvancedSearch
    {
        string MakeSearchString(AdvancedSearchGlue glue, string conditionType, string columnType, SystemModelPropertyRelationType columnRelationType, string column, bool status, string type, string keyword);
        PagedListRequestModel ProccessRequest(PagedListRequestModel request, string defaultSortColumn, string defaultSortType);
        string MakeQuery<Model>(string input, string tableName);
        Expression<Func<Model, bool>> MakeExpression<Model>(PagedListRequestModel requestModel, string defaultSortColumn, string defaultSortType);
        string MakeWhereCondition(string input, string tableName);
        string MakeWhereCondition(string input, string tableName, List<(string EnumName, int Index)> enumList);
    }
}
