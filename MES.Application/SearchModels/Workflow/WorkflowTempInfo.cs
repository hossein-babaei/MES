using MES.Application.SearchModels.WorkflowProcess;

namespace MES.Application.SearchModels.Workflow
{
    public class WorkflowTempInfoSearchModel
    {
        public long Id { get; set; }
        public string DataRowId { get; set; }
        public long WorkflowProcessTemplateId { get; set; }
        public WorkflowProcessTemplateSearchModel WorkflowProcessTemplate { get; set; }
        public long WorkflowInfoId { get; set; }
        public WorkflowInfoSearchModel WorkflowInfo { get; set; }
    }
}
