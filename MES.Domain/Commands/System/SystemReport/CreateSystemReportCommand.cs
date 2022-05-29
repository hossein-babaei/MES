using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemReport
{
    public class CreateSystemReportCommand : SystemReportCommand
    {
        public CreateSystemReportCommand()
        {

        }

        public CreateSystemReportCommand(string title, SystemReportDataType systemReportDataType, long systemReportConnectionId, long systemReportQueryDataId)
        {
            Title = title;
            ReportDataType = systemReportDataType;
            SystemReportConnectionId = systemReportConnectionId;
            SystemReportQueryDataId = systemReportQueryDataId;
        }
    }
}
