using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.Workflow.WorkflowStepData
{
    public class WorkflowStepDataCommand : Command
    {
        public long Id { get; set; }
        public string PropertyName { get; set; }
        public string PropertyValue { get; set; }
        public WorkflowStepDataPropType PropertyType { get; set; }
        public long WorkflowStepId { get; set; }
    }
}
