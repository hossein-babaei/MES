namespace MES.Domain.Commands.System.SystemReportListParameterDetail
{
    public class DeleteSystemReportListParameterDetailCommand : SystemReportListParameterDetailCommand
    {
        public DeleteSystemReportListParameterDetailCommand()
        {

        }

        public DeleteSystemReportListParameterDetailCommand(long id)
        {
            Id = id;
        }
    }
}
