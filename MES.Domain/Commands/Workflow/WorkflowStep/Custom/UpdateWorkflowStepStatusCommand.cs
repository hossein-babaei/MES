using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.Workflow.WorkflowStep.Custom
{
    public class UpdateWorkflowStepStatusCommand : Command
    {
        public string DataRowId { get; set; }
        public long ProcessTemplateId { get; set; }
        public string ModifierUserId { get; set; }
        public int StepSequence { get; set; }
        public WorkflowStepStatus Status { get; set; }
    }
}
