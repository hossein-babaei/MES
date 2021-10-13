namespace MES.Domain.Commands.Workflow.WorkflowMessageCategory
{
    public class EditWorkflowMessageCategoryCommand : WorkflowMessageCategoryCommand
    {
        public EditWorkflowMessageCategoryCommand()
        {

        }

        public EditWorkflowMessageCategoryCommand(long id, string title, string userId)
        {
            Id = id;
            Title = title;
            UserId = userId;
        }
    }
}
