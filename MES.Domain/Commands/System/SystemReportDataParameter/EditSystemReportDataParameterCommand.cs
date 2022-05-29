namespace MES.Domain.Commands.System.SystemReportDataParameter
{
    public class EditSystemReportDataParameterCommand : SystemReportDataParameterCommand
    {
        public EditSystemReportDataParameterCommand()
        {

        }

        public EditSystemReportDataParameterCommand(long id, long systemReportId, long systemReportParameterId, string defaultValue)
        {
            Id = id;
            SystemReportId = systemReportId;
            SystemReportParameterId = systemReportParameterId;
            DefaultValue = defaultValue;
        }
    }
}
