using MES.Application.Library.DTO;
using MES.Domain.Core.Commands;
using System.Collections.Generic;

namespace MES.Domain.Commands.Workflow.WorkflowStep.Custom
{
    public class CreateWorkflowNextStepCommand : Command
    {
        public string DataRowId { get; set; }
        public long ProcessTemplateId { get; set; }
        public string UserId { get; set; }
        public int StepSequence { get; set; }
        public long? PrevStepId { get; set; }
        public long? FunctionId { get; set; }
        public long? RouteId { get; set; }
        public string StepTitle { get; set; }
        public string MessageTitle { get; set; }
        public string MessageContent { get; set; }
        public string MessageAttachment { get; set; }
        public List<string> Receivers { get; set; }
        public List<WorkflowStepDataDTO> StepData { get; set; }
        public int? ReturnToStepSequence { get; set; }
    }
}
