namespace MES.Domain.Commands.System.SystemReportListParameter
{
    public class EditSystemReportListParameterCommand : SystemReportListParameterCommand
    {
        public EditSystemReportListParameterCommand()
        {

        }

        public EditSystemReportListParameterCommand(long id, string title)
        {
            Id = id;
            Title = title;
        }
    }
}
