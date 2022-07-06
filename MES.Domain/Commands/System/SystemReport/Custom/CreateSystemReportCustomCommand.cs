namespace MES.Domain.Commands.System.SystemReport.Custom
{
    public class CreateSystemReportCustomCommand : SystemReportCommand
    {
        public long[] SystemReportParameterId { get; set; }
    }
}
