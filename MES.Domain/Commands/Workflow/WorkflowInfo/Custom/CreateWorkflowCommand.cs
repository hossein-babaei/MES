using MES.Application.Library.DTO;
using MES.Domain.Core.Commands;
using System.Collections.Generic;

namespace MES.Domain.Commands.Workflow.WorkflowInfo.Custom
{
    public class CreateWorkflowCommand : Command
    {
        public long ProcessTemplateId { get; set; }
        public string UserId { get; set; }
        public string StepTitle { get; set; }
        public long FunctionId { get; set; }
        public long RouteId { get; set; }
        public string MessageTitle { get; set; }
        public string MessageContent { get; set; }
        public string MessageAttachment { get; set; }
        public List<string> Receivers { get; set; }
        public List<WorkflowStepDataDTO> StepData { get; set; }
    }
}
