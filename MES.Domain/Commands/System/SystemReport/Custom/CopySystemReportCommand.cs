using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemReport.Custom
{
    public class CopySystemReportCommand : Command
    {
        public string RowId { get; set; }
    }
}
