using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.Workflow.WorkflowMessageCategory
{
    public class WorkflowMessageCategoryCommand : Command
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string UserId { get; set; }
    }
}
