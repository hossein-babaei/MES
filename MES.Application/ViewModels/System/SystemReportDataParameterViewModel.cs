using MES.Application.Library.Enums;

namespace MES.Application.ViewModels.System
{
    public class SystemReportDataParameterViewModel
    {
        public long Id { get; set; }
        public int Sequence { get; set; }
        public long SystemReportId { get; set; }
        public long SystemReportParameterId { get; set; }
        public string FilterColumn { get; set; }
        public string FilterColumnType { get; set; }
        public ReportFilterOperator FilterOperator { get; set; }
        public string DefaultValue { get; set; }
        public string LookupPlaceholder { get; set; }
        public bool SystemicValueVisibility { get; set; }
        public long? SystemicValueId { get; set; }
        public int? Row { get; set; }
        public int? Column { get; set; }
        public string RowId { get; set; }
    }

    public class SystemReportDataParameterItemViewerViewModel
    {
        public long Id { get; set; }
        public int Sequence { get; set; }
        public long SystemReportId { get; set; }
        public long SystemReportParameterId { get; set; }
        public SystemReportParameterItemViewerViewModel SystemReportParameter { get; set; }
        public string FilterColumn { get; set; }
        public string FilterColumnType { get; set; }
        public ReportFilterOperator FilterOperator { get; set; }
        public string DefaultValue { get; set; }
        public string LookupPlaceholder { get; set; }
        public bool SystemicValueVisibility { get; set; }
        public long? SystemicValueId { get; set; }
        public SystemReportDataParameterSystemicValueViewModel SystemicValue { get; set; }
        public int? Row { get; set; }
        public int? Column { get; set; }
        public string RowId { get; set; }
    }
}
