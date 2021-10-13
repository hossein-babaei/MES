using MES.Application.Library.Enums;
using System;

namespace MES.Domain.Commands.Workflow.WorkflowStep
{
    public class DeleteWorkflowStepCommand : WorkflowStepCommand
    {
        public DeleteWorkflowStepCommand()
        {

        }

        public DeleteWorkflowStepCommand(long id, string title, int? returnToStepSequence, WorkflowStepStatus status, long workflowInfoId, long functionId, long? routeId, long? previousStepId, DateTime createDateTime, string creatorId)
        {
            Id = id;
            Title = title;
            ReturnToStepSequence = returnToStepSequence;
            Status = status;
            WorkflowInfoId = workflowInfoId;
            FunctionId = functionId;
            RouteId = routeId;
            PreviousStepId = previousStepId;
            CreateDateTime = createDateTime;
            CreatorId = creatorId;
        }
    }
}
