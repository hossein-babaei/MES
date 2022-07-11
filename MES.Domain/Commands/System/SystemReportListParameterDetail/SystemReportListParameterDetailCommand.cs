using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemReportListParameterDetail
{
    public class SystemReportListParameterDetailCommand : Command
    {
        public long Id { get; set; }
        public string ListKey { get; set; }
        public string ListValue { get; set; }
        public long ReportListParameterId { get; set; }
    }
}
