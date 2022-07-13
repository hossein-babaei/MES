using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemReportListParameterDetail
{
    public class EditSystemReportListParameterDetailCommand : Command
    {
        public long Id { get; set; }
        public string ListKey { get; set; }
        public string ListValue { get; set; }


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
