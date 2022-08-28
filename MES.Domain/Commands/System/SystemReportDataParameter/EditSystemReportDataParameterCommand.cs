using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemReportDataParameter
{
    public class EditSystemReportDataParameterCommand : SystemReportDataParameterCommand
    {
        public EditSystemReportDataParameterCommand()
        {

        }

        public EditSystemReportDataParameterCommand(long id, long systemReportId, long systemReportParameterId, string filterColumn, string filterColumnType, ReportFilterOperator filterOperator, string defaultValue, string lookupPlaceholder, bool systemicValueVisibility, long? systemicValueId, int? row, int? column)
        {
            Id = id;
            SystemReportId = systemReportId;
            SystemReportParameterId = systemReportParameterId;
            FilterColumn = filterColumn;
            FilterColumnType = filterColumnType;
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
