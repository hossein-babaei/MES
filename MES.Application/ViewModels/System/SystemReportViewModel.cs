using MES.Application.Library.Enums;

namespace MES.Application.ViewModels.System
{
    public class SystemReportViewModel
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public SystemReportType ReportType { get; set; }
        public SystemReportDataType ReportDataType { get; set; }
        public long SystemReportConnectionId { get; set; }
        public long SystemReportQueryDataId { get; set; }
        public string RowId { get; set; }
    }
}
