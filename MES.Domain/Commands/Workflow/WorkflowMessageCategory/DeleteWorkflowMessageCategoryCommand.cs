namespace MES.Domain.Commands.Workflow.WorkflowMessageCategory
{
    public class DeleteWorkflowMessageCategoryCommand : WorkflowMessageCategoryCommand
    {
        public DeleteWorkflowMessageCategoryCommand()
        {

        }

        public DeleteWorkflowMessageCategoryCommand(long id, string title, string userId)
        {
            Id = id;
            Title = title;
            UserId = userId;
        }
    }
}
