using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemReport
{
    public class EditSystemReportCommand : SystemReportCommand
    {
        public EditSystemReportCommand()
        {

        }

        public EditSystemReportCommand(long id, string title, SystemReportType systemReportType, SystemReportDataType systemReportDataType, int? maximumParameterDisplayColumn, long systemReportConnectionId, long systemReportQueryDataId, long systemFunctionId)
        {
            Id = id;
            Title = title;
            ReportType = systemReportType;
            ReportDataType = systemReportDataType;
            MaximumParameterDisplayColumn = maximumParameterDisplayColumn;
            SystemReportConnectionId = systemReportConnectionId;
            SystemReportQueryDataId = systemReportQueryDataId;
            SystemFunctionId = systemFunctionId;
        }
    }
}
