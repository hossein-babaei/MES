using System.Collections.Generic;

namespace MES.Application.ViewModels.System
{
    public class SystemReportListParameterViewModel
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string RowId { get; set; }
    }

    public class SystemReportListParameterItemViewerViewModel
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string RowId { get; set; }
        public List<SystemReportListParameterDetailViewModel> SystemReportListParameters { get; set; }
    }
}
