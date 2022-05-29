namespace MES.Domain.Commands.System.SystemReportListParameter
{
    public class DeleteSystemReportListParameterCommand : SystemReportListParameterCommand
    {
        public DeleteSystemReportListParameterCommand()
        {

        }

        public DeleteSystemReportListParameterCommand(long id)
        {
            Id = id;
        }
    }
}
