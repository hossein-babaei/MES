using MES.Application.Library.Enums;

namespace MES.Application.Library.DTO
{
    public class WorkflowStepDataDTO
    {
        public string PropertyName { get; set; }
        public string PropertyValue { get; set; }
        public WorkflowStepDataPropType PropertyType { get; set; }
    }
}
