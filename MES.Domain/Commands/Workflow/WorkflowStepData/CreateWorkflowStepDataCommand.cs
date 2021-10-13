using MES.Application.Library.Enums;

namespace MES.Domain.Commands.Workflow.WorkflowStepData
{
    public class CreateWorkflowStepDataCommand : WorkflowStepDataCommand
    {
        public CreateWorkflowStepDataCommand()
        {

        }

        public CreateWorkflowStepDataCommand(string propertyName, string propertyValue, WorkflowStepDataPropType propertyType)
        {
            Id = 0;
            PropertyName = propertyName;
            PropertyValue = propertyValue;
            PropertyType = propertyType;
        }
    }
}
