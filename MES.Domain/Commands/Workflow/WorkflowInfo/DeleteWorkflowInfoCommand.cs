using System;

namespace MES.Domain.Commands.Workflow.WorkflowInfo
{
    public class DeleteWorkflowInfoCommand : WorkflowInfoCommand
    {
        public DeleteWorkflowInfoCommand()
        {

        }

        public DeleteWorkflowInfoCommand(long id, long sequence, DateTime createDateTime, string creatorId, string modifierId)
        {
            Id = id;
            Sequence = sequence;
            CreateDateTime = createDateTime;
            LastModifiedDateTime = DateTime.Now;
            CreatorId = creatorId;
            ModifierUserId = modifierId;
        }
    }
}
