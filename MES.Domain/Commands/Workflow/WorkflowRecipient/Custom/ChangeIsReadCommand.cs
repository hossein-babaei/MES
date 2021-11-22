using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.Workflow.WorkflowRecipient.Custom
{
    public class ChangeIsReadCommand : Command
    {
        public string RowId { get; set; }
        public string ModifierId { get; set; }
    }
}
