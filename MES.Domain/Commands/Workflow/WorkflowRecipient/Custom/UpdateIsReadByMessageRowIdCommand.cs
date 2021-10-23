using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.Workflow.WorkflowRecipient.Custom
{
    public class UpdateIsReadByMessageRowIdCommand : Command
    {
        public string MessageRowId { get; set; }
        public string ReceiverId { get; set; }
    }
}
