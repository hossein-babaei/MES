using System;
using System.Linq.Expressions;
using X.PagedList;

namespace MES.Application.Library.GlobalSearch
{
    public interface IGlobalSearchService
    {
        PagedListRequestModel ProccessRequest(PagedListRequestModel request, string defaultSortColumn, string defaultSortType);
        Expression<Func<Model, bool>> MakeExpression<Model>(PagedListRequestModel requestModel, string defaultSortColumn, string defaultSortType);
    }
}
