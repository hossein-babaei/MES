using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemReport
{
    public class SystemReportCommand : Command
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public SystemReportType ReportType { get; set; }
        public SystemReportDataType ReportDataType { get; set; }
        public int? MaximumParameterDisplayColumn { get; set; }
        public long SystemReportConnectionId { get; set; }
        public long? SystemReportQueryDataId { get; set; }
        public string StoredProcedureName { get; set; }
        public long SystemFunctionId { get; set; }
    }
}
