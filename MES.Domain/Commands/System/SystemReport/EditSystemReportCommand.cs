using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemReport
{
    public class EditSystemReportCommand : SystemReportCommand
    {
        public EditSystemReportCommand()
        {

        }

        public EditSystemReportCommand(long id, string title, SystemReportDataType systemReportDataType, long systemReportConnectionId, long systemReportQueryDataId)
        {
            Id = id;
            Title = title;
            ReportDataType = systemReportDataType;
            SystemReportConnectionId = systemReportConnectionId;
            SystemReportQueryDataId = systemReportQueryDataId;
        }
    }
}
