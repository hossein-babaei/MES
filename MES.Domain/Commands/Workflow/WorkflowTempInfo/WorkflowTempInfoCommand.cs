using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.Workflow.WorkflowTempInfo
{
    public class WorkflowTempInfoCommand : Command
    {
        public long Id { get; set; }
        public string DataRowId { get; set; }
        public long WorkflowProcessTemplateId { get; set; }
        public long WorkflowInfoId { get; set; }
    }
}
