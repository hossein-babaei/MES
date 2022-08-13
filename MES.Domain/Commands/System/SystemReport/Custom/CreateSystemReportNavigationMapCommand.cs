using MES.Domain.Core.Commands;
using System.Collections.Generic;

namespace MES.Domain.Commands.System.SystemReport.Custom
{
    public class CreateSystemReportNavigationMapCommand : Command
    {
        public string ReportRowId { get; set; }
        public List<SystemReportNavigationMapItemsCommand> Items { get; set; }
    }

    public class SystemReportNavigationMapItemsCommand
    {
        public long Id { get; set; }
        public long TypeId { get; set; }
    }
}
