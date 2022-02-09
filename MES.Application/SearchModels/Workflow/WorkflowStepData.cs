using MES.Application.Library.Enums;

namespace MES.Application.SearchModels.Workflow
{
    public class WorkflowStepDataSearchModel
    {
        public long Id { get; set; }
        public string PropertyName { get; set; }
        public string PropertyValue { get; set; }
        public WorkflowStepDataPropType PropertyType { get; set; }
        public long WorkflowStepId { get; set; }
        public WorkflowStepSearchModel WorkflowStep { get; set; }
    }
}
