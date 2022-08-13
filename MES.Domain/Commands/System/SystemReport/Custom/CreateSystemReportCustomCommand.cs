using MES.Application.Library.Enums;
using System.Collections.Generic;

namespace MES.Domain.Commands.System.SystemReport.Custom
{
    public class CreateSystemReportCustomCommand : SystemReportCommand
    {
        public List<SystemReportParameterDetailCommand> Parameters { get; set; }
    }
}
