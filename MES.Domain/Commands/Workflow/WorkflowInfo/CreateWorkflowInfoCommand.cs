using System;

namespace MES.Domain.Commands.Workflow.WorkflowInfo
{
    public class CreateWorkflowInfoCommand : WorkflowInfoCommand
    {
        public CreateWorkflowInfoCommand()
        {

        }

        public CreateWorkflowInfoCommand(long sequence, string creatorId)
        {
            Id = 0;
            Sequence = sequence;
            CreateDateTime = DateTime.Now;
            LastModifiedDateTime = DateTime.Now;
            CreatorId = creatorId;
        }
    }
}
