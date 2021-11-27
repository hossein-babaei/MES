using MES.Application.Library.Enums;
using System;

namespace MES.Domain.Commands.Workflow.WorkflowStep
{
    public class EditWorkflowStepCommand : WorkflowStepCommand
    {
        public EditWorkflowStepCommand()
        {

        }

        public EditWorkflowStepCommand(long id, string title, int entrySequence, int? returnToStepSequence, WorkflowStepStatus status, long workflowInfoId, long functionId, long? routeId, long? previousStepId, DateTime createDateTime, string creatorId, string modifierId)
        {
            Id = id;
            Title = title;
            EntrySequence = entrySequence;
            ReturnToStepSequence = returnToStepSequence;
            Status = status;
            WorkflowInfoId = workflowInfoId;
            FunctionId = functionId;
            RouteId = routeId;
            PreviousStepId = previousStepId;
            CreateDateTime = createDateTime;
            CreatorId = creatorId;
            ModifierId = modifierId;
        }
    }
}
