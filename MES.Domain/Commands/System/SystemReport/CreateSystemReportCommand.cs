using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemReport
{
    public class CreateSystemReportCommand : SystemReportCommand
    {
        public CreateSystemReportCommand()
        {

        }

        public CreateSystemReportCommand(string title, SystemReportType systemReportType, SystemReportDataType systemReportDataType, int? maximumParameterDisplayColumn, long systemReportConnectionId, long? systemReportQueryDataId, string storedProcedureName, long systemFunctionId)
        {
            Title = title;
            ReportType = systemReportType;
            ReportDataType = systemReportDataType;
            MaximumParameterDisplayColumn = maximumParameterDisplayColumn;
            SystemReportConnectionId = systemReportConnectionId;
            SystemReportQueryDataId = systemReportQueryDataId;
            StoredProcedureName = storedProcedureName;
            SystemFunctionId = systemFunctionId;
        }
    }
}
