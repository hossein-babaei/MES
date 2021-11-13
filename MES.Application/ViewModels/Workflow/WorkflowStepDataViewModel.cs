using MES.Application.Library.Enums;

namespace MES.Application.ViewModels.Workflow
{
    public class WorkflowStepDataViewModel
    {
        public long Id { get; set; }
        public string PropertyName { get; set; }
        public string PropertyValue { get; set; }
        public WorkflowStepDataPropType PropertyType { get; set; }
        public long WorkflowStepId { get; set; }
        public string RowId { get; set; }
    }
}
