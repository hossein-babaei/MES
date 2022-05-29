namespace MES.Domain.Commands.System.SystemReportDataParameter
{
    public class DeleteSystemReportDataParameterCommand : SystemReportDataParameterCommand
    {
        public DeleteSystemReportDataParameterCommand()
        {

        }

        public DeleteSystemReportDataParameterCommand(long id)
        {
            Id = id;
        }
    }
}
