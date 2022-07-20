using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemReportDataParameter
{
    public class EditSystemReportDataParameterCommand : SystemReportDataParameterCommand
    {
        public EditSystemReportDataParameterCommand()
        {

        }

        public EditSystemReportDataParameterCommand(long id, long systemReportId, long systemReportParameterId, string filterColumn, ReportFilterOperator filterOperator, string defaultValue)
        {
            Id = id;
            SystemReportId = systemReportId;
            SystemReportParameterId = systemReportParameterId;
            FilterColumn = filterColumn;
            FilterOperator = filterOperator;
            DefaultValue = defaultValue;
        }
    }
}
