using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemReportDataParameter
{
    public class CreateSystemReportDataParameterCommand : SystemReportDataParameterCommand
    {
        public CreateSystemReportDataParameterCommand()
        {

        }

        public CreateSystemReportDataParameterCommand(long systemReportId, long systemReportParameterId, string filterColumn, ReportFilterOperator filterOperator, string defaultValue, string lookupPlaceholder, bool systemicValueVisibility, long? systemicValueId, int? row, int? column)
        {
            SystemReportId = systemReportId;
            SystemReportParameterId = systemReportParameterId;
            FilterColumn = filterColumn;
            FilterOperator = filterOperator;
            DefaultValue = defaultValue;
            LookupPlaceholder = lookupPlaceholder;
            SystemicValueVisibility = systemicValueVisibility;
            SystemicValueId = systemicValueId;
            Row = row;
            Column = column;
        }
    }
}
