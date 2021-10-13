using MES.Application.Library.Enums;

namespace MES.Domain.Commands.Workflow.WorkflowStepData
{
    public class EditWorkflowStepDataCommand : WorkflowStepDataCommand
    {
        public EditWorkflowStepDataCommand()
        {

        }

        public EditWorkflowStepDataCommand(long id, string propertyName, string propertyValue, WorkflowStepDataPropType propertyType)
        {
            Id = id;
            PropertyName = propertyName;
            PropertyValue = propertyValue;
            PropertyType = propertyType;
        }
    }
}
