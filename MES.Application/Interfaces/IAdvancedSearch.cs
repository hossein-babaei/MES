using MES.Application.Library.Enums;
using System.Collections.Generic;
using X.PagedList;

namespace MES.Application.Interfaces
{
    public interface IAdvancedSearchService
    {
        string MakeSearchString(AdvancedSearchGlue glue, string conditionType, string columnType, SystemModelPropertyRelationType columnRelationType, string column, bool status, string type, string keyword);
        PagedListRequestModel ProccessRequest(PagedListRequestModel request, string defaultSortColumn, string defaultSortType);
        string MakeQuery(string[] input, string tableName);
        string MakeWhereCondition(string[] input, string tableName);
        string MakeWhereCondition(string[] input, string tableName, List<(string EnumName, int Index)> enumList);
    }
}
