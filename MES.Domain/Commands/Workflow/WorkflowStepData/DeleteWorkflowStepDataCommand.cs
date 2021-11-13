using MES.Application.Library.Enums;

namespace MES.Domain.Commands.Workflow.WorkflowStepData
{
    public class DeleteWorkflowStepDataCommand : WorkflowStepDataCommand
    {
        public DeleteWorkflowStepDataCommand()
        {

        }

        public DeleteWorkflowStepDataCommand(long id)
        {
            Id = id;
        }
    }
}
