namespace MES.Domain.Commands.System.SystemReport
{
    public class DeleteSystemReportCommand : SystemReportCommand
    {
        public DeleteSystemReportCommand()
        {

        }

        public DeleteSystemReportCommand(long id)
        {
            Id = id;
        }
    }
}
