using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemReportListParameterDetail.Custom
{
    public class EditSystemReportListParameterDetailWithTranslateCommand : Command
    {
        public long Id { get; set; }
        public string ListKey { get; set; }
        public string ListValue { get; set; }
        public long ReportListParameterId { get; set; }
    }
}
