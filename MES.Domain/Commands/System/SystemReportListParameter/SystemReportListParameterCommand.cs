using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemReportListParameter
{
    public class SystemReportListParameterCommand : Command
    {
        public long Id { get; set; }
        public string ListKey { get; set; }
        public string ListValue { get; set; }
    }
}
