namespace MES.Domain.Commands.System.SystemReportParameter
{
    public class DeleteSystemReportParameterCommand : SystemReportParameterCommand
    {
        public DeleteSystemReportParameterCommand()
        {

        }

        public DeleteSystemReportParameterCommand(long id)
        {
            Id = id;
        }
    }
}
