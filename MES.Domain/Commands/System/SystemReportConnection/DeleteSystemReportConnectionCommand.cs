namespace MES.Domain.Commands.System.SystemReportConnection
{
    public class DeleteSystemReportConnectionCommand : SystemReportConnectionCommand
    {
        public DeleteSystemReportConnectionCommand()
        {

        }

        public DeleteSystemReportConnectionCommand(long id)
        {
            Id = id;
        }
    }
}
