using System;

namespace MES.Domain.Commands.WorkflowProcess.WorkflowProcessTemplate
{
    public class CreateWorkflowProcessTemplateCommand : WorkflowProcessTemplateCommand
    {
        public CreateWorkflowProcessTemplateCommand()
        {

        }

        public CreateWorkflowProcessTemplateCommand(string title, DateTime createDateTime, DateTime lastModifiedDateTime, string creatorId, string modifierUserId)
        {
            Title = title;
            CreateDateTime = createDateTime;
            LastModifiedDateTime = lastModifiedDateTime;
            CreatorId = creatorId;
            ModifierUserId = modifierUserId;
        }
    }
}
