using MES.Application.Library.Enums;
using System;

namespace MES.Domain.Commands.Workflow.WorkflowStep
{
    public class CreateWorkflowStepCommand : WorkflowStepCommand
    {
        public CreateWorkflowStepCommand()
        {

        }

        public CreateWorkflowStepCommand(string title, int entrySequence, int? returnToStepSequence, WorkflowStepStatus status, long workflowInfoId, long functionId, long? routeId, long? previousStepId, string creatorId, string modifierId)
        {
            Title = title;
            EntrySequence = entrySequence;
            ReturnToStepSequence = returnToStepSequence;
            Status = status;
            WorkflowInfoId = workflowInfoId;
            FunctionId = functionId;
            RouteId = routeId;
            PreviousStepId = previousStepId;
            CreateDateTime = DateTime.Now;
            CreatorId = creatorId;
            ModifierId = modifierId;
        }
    }
}
