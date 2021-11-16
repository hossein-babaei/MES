using MES.Application.Library.Enums;
using System;

namespace MES.Domain.DirectCommands.Workflow.WorkflowStep
{
    public class WorkflowStepDiagramCommand
    {
        public long Id { get; set; }
        public DateTime CreateDateTime { get; set; }
        public string StepRowId { get; set; }
        public string Title { get; set; }
        public int StepSequence { get; set; }
        public int? ReturnToStepSequence { get; set; }
        public WorkflowStepStatus Status { get; set; }
        public string CreatorName { get; set; }
        public string ModifierName { get; set; }
    }
}
