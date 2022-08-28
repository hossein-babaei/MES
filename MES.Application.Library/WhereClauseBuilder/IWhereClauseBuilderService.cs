using MES.Application.Library.WhereClauseBuilder.Models;
using System.Collections.Generic;

namespace MES.Application.Library.WhereClauseBuilder
{
    public interface IWhereClauseBuilderService
    {
        public string MakeWhereCondition(List<MakeWhereInputModel> input);
    }
}
