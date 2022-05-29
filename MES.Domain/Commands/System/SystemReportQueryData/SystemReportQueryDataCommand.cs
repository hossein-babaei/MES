using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemReportQueryData
{
    public class SystemReportQueryDataCommand : Command
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string QueryString { get; set; }
    }
}
