using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemReport
{
    public class CreateSystemReportCommand : SystemReportCommand
    {
        public CreateSystemReportCommand()
        {

        }

        public CreateSystemReportCommand(string title, SystemReportType systemReportType, SystemReportDataType systemReportDataType, long systemReportConnectionId, long systemReportQueryDataId, long systemFunctionId)
        {
            Title = title;
            ReportType = systemReportType;
            ReportDataType = systemReportDataType;
            SystemReportConnectionId = systemReportConnectionId;
            SystemReportQueryDataId = systemReportQueryDataId;
            SystemFunctionId = systemFunctionId;
        }
    }
}
