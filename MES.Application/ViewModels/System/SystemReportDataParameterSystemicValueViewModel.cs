using MES.Application.Library.Enums;

namespace MES.Application.ViewModels.System
{
    public class SystemReportDataParameterSystemicValueViewModel
    {
        public long Id { get; set; }
        public string ValueTitle { get; set; }
        public SystemReportParameterType ValueType { get; set; }
        public string RowId { get; set; }
    }
}
