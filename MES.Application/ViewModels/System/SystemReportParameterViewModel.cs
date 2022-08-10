using MES.Application.Library.Enums;

namespace MES.Application.ViewModels.System
{
    public class SystemReportParameterViewModel
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public SystemReportParameterType ParameterType { get; set; }
        public long? SystemReportListParameterId { get; set; }
        public string RowId { get; set; }
    }

    public class SystemReportParameterItemViewerViewModel
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public SystemReportParameterType ParameterType { get; set; }
        public long? SystemReportListParameterId { get; set; }
        public SystemReportListParameterItemViewerViewModel SystemReportListParameter { get; set; }
        public string RowId { get; set; }
    }
}
