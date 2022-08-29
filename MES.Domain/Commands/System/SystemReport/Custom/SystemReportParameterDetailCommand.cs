using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemReport.Custom
{
    public class SystemReportParameterDetailCommand
    {
        public long SystemReportParameterId { get; set; }
        public int Sequence { get; set; }
        public string FilterColumn { get; set; }
        public string FilterColumnType { get; set; }
        public string DefaultValue { get; set; }
        public string LookupPlaceholder { get; set; }
        public long? SystemicValueId { get; set; }
        public bool SystemicValueVisibility { get; set; }
        public ReportFilterOperator FilterOperator { get; set; }
        public int? Row { get; set; }
        public int? Column { get; set; }
        public string RowId { get; set; }
    }
}
