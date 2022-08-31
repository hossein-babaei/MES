using MES.Application.Library.WhereClauseBuilder.Models;
using System.Collections.Generic;

namespace MES.Domain.DirectCommands.System.SystemReport
{
    public class ProcessViewerPostRequestCommand
    {
        public List<MakeWhereInputModel> WhereClauseList { get; set; }
    }
}
