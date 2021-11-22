using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.Workflow.WorkflowRecipient.Custom
{
    public class MoveToFolderCommand : Command
    {
        public string RowId { get; set; }
        public string DestinationType { get; set; }
        public string CategoryRowId { get; set; }
        public string ModifierId { get; set; }
    }
}
