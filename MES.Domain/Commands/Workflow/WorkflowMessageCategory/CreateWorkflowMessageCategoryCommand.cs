namespace MES.Domain.Commands.Workflow.WorkflowMessageCategory
{
    public class CreateWorkflowMessageCategoryCommand : WorkflowMessageCategoryCommand
    {
        public CreateWorkflowMessageCategoryCommand()
        {

        }

        public CreateWorkflowMessageCategoryCommand(string title, string userId)
        {
            Id = 0;
            Title = title;
            UserId = userId;
        }
    }
}
