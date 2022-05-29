namespace MES.Domain.Commands.System.SystemReportDataParameter
{
    public class CreateSystemReportDataParameterCommand : SystemReportDataParameterCommand
    {
        public CreateSystemReportDataParameterCommand()
        {

        }

        public CreateSystemReportDataParameterCommand(long systemReportId, long systemReportParameterId, string defaultValue)
        {
            SystemReportId = systemReportId;
            SystemReportParameterId = systemReportParameterId;
            DefaultValue = defaultValue;
        }
    }
}
