using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.Workflow.WorkflowInfo.Custom
{
    public class CloseWorkflowCommand : Command
    {
        public string DataRowId { get; set; }
        public long ProcessTemplateId { get; set; }
        public string UserId { get; set; }
        public WorkflowStepStatus? PreviousStepStatus { get; set; }
    }
}
