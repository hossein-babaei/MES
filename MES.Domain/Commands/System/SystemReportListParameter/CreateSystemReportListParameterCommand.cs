namespace MES.Domain.Commands.System.SystemReportListParameter
{
    public class CreateSystemReportListParameterCommand : SystemReportListParameterCommand
    {
        public CreateSystemReportListParameterCommand()
        {

        }

        public CreateSystemReportListParameterCommand(string title)
        {
            Title = title;
        }
    }
}
