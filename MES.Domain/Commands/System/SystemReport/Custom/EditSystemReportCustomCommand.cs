using System.Collections.Generic;

namespace MES.Domain.Commands.System.SystemReport.Custom
{
    public class EditSystemReportCustomCommand : SystemReportCommand
    {
        public List<SystemReportParameterDetailCommand> Parameters { get; set; }
    }
}
