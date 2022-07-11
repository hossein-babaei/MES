namespace MES.Domain.Commands.System.SystemReportListParameterDetail
{
    public class CreateSystemReportListParameterDetailCommand : SystemReportListParameterDetailCommand
    {
        public CreateSystemReportListParameterDetailCommand()
        {

        }

        public CreateSystemReportListParameterDetailCommand(string listKey, string listValue, long reportListParameterId)
        {
            ListKey = listKey;
            ListValue = listValue;
            ReportListParameterId = reportListParameterId;
        }
    }
}
