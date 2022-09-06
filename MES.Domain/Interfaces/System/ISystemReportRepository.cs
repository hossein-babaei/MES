using MES.Application.Library.Enums;
using MES.Application.Library.WhereClauseBuilder.Models;
using MES.Domain.Base.Interfaces;
using MES.Domain.DirectCommands.System.SystemReport;
using MES.Domain.Models.System;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Domain.Interfaces.System
{
    public interface ISystemReportRepository : IRepository<SystemReport>
    {
        public Task<(string SheetData, byte[] SheetBytes)> ProcessViewerDatasheetPostRequest(string connectionString, string queryString, string reportTitle, SystemReportDataType reportDataType, string storedProcedureName, List<(string FilterColumn, ReportFilterOperator FilterOperator, string Value)> filters, List<MakeWhereInputModel> whereCluaseList);
    }
}
