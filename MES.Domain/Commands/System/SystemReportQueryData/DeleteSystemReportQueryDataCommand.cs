namespace MES.Domain.Commands.System.SystemReportQueryData
{
    public class DeleteSystemReportQueryDataCommand : SystemReportQueryDataCommand
    {
        public DeleteSystemReportQueryDataCommand()
        {

        }

        public DeleteSystemReportQueryDataCommand(long id)
        {
            Id = id;
        }
    }
}
