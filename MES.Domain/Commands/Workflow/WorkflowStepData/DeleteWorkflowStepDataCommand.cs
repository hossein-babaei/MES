using MES.Application.Library.Enums;

namespace MES.Domain.Commands.Workflow.WorkflowStepData
{
    public class DeleteWorkflowStepDataCommand : WorkflowStepDataCommand
    {
        public DeleteWorkflowStepDataCommand()
        {

        }

        public DeleteWorkflowStepDataCommand(long id, string propertyName, string propertyValue, WorkflowStepDataPropType propertyType)
        {
            Id = id;
            PropertyName = propertyName;
            PropertyValue = propertyValue;
            PropertyType = propertyType;
        }
    }
}
