using System;

namespace MES.Domain.Commands.Workflow.WorkflowInfo
{
    public class EditWorkflowInfoCommand : WorkflowInfoCommand
    {
        public EditWorkflowInfoCommand()
        {

        }

        public EditWorkflowInfoCommand(long id, long sequence, DateTime createDateTime, string creatorId, string modifierId)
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
