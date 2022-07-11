using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemReportListParameter
{
    public class SystemReportListParameterCommand : Command
    {
        public long Id { get; set; }
        public string Title { get; set; }
    }
}
