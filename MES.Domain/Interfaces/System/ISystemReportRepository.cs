using MES.Application.Library.WhereClauseBuilder.Models;
using MES.Domain.Base.Interfaces;
using MES.Domain.DirectCommands.System.SystemReport;
using MES.Domain.Models.System;
using System;
using System.Collections.Generic;

namespace MES.Domain.Interfaces.System
{
    public interface ISystemReportRepository : IRepository<SystemReport>
    {
        public (string SheetData, byte[] SheetBytes) ProcessViewerDatasheetPostRequest(string connectionString, string queryString, string reportTitle, List<MakeWhereInputModel> whereCluaseList);
    }
}
