using System;

namespace MES.Domain.Commands.WorkflowProcess.WorkflowProcessTemplate
{
    public class EditWorkflowProcessTemplateCommand : WorkflowProcessTemplateCommand
    {
        public EditWorkflowProcessTemplateCommand()
        {

        }

        public EditWorkflowProcessTemplateCommand(long id, string title, DateTime createDateTime, DateTime lastModifiedDateTime, string creatorId, string modifierUserId)
        {
            Id = id;
            Title = title;
            CreateDateTime = createDateTime;
            LastModifiedDateTime = lastModifiedDateTime;
            CreatorId = creatorId;
            ModifierUserId = modifierUserId;
        }
    }
}
