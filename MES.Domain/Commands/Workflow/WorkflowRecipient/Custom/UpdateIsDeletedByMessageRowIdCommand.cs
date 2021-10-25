using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.Workflow.WorkflowRecipient.Custom
{
    public class UpdateIsDeletedByMessageRowIdCommand : Command
    {
        public string MessageRowId { get; set; }
        public string ReceiverId { get; set; }
    }
}
