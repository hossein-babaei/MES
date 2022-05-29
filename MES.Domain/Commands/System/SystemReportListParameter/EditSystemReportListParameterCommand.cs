namespace MES.Domain.Commands.System.SystemReportListParameter
{
    public class EditSystemReportListParameterCommand : SystemReportListParameterCommand
    {
        public EditSystemReportListParameterCommand()
        {

        }

        public EditSystemReportListParameterCommand(long id, string listKey, string listValue)
        {
            Id = id;
            ListKey = listKey;
            ListValue = listValue;
        }
    }
}
