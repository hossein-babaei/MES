using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemReportDataParameter
{
    public class CreateSystemReportDataParameterCommand : SystemReportDataParameterCommand
    {
        public CreateSystemReportDataParameterCommand()
        {

        }

        public CreateSystemReportDataParameterCommand(long systemReportId, long systemReportParameterId, string filterColumn, ReportFilterOperator filterOperator, string defaultValue)
        {
            SystemReportId = systemReportId;
            SystemReportParameterId = systemReportParameterId;
            FilterColumn = filterColumn;
            FilterOperator = filterOperator;
            DefaultValue = defaultValue;
        }
    }
}
