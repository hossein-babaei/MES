namespace MES.Domain.Commands.System.SystemReportListParameterDetail
{
    public class EditSystemReportListParameterDetailCommand : SystemReportListParameterDetailCommand
    {
        public EditSystemReportListParameterDetailCommand()
        {

        }

        public EditSystemReportListParameterDetailCommand(long id, string listKey, string listValue)
        {
            Id = id;
            ListKey = listKey;
            ListValue = listValue;
        }
    }
}
