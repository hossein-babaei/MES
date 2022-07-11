namespace MES.Domain.Commands.System.SystemReportDataParameterSystemicValue
{
    public class DeleteSystemReportDataParameterSystemicValueCommand : SystemReportDataParameterSystemicValueCommand
    {
        public DeleteSystemReportDataParameterSystemicValueCommand()
        {

        }

        public DeleteSystemReportDataParameterSystemicValueCommand(long id)
        {
            Id = id;
        }
    }
}
