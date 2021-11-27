using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;
using System;

namespace MES.Domain.Commands.Workflow.WorkflowStep
{
    public class WorkflowStepCommand : Command
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public int EntrySequence { get; set; }
        public int? ReturnToStepSequence { get; set; }
        public WorkflowStepStatus Status { get; set; }
        public long WorkflowInfoId { get; set; }
        public long FunctionId { get; set; }
        public long? RouteId { get; set; }
        public long? PreviousStepId { get; set; }
        public DateTime CreateDateTime { get; set; }
        public string CreatorId { get; set; }
        public string ModifierId { get; set; }
    }
}
