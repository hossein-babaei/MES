using System;

namespace MES.Application.ViewModels.Workflow
{
    public class WorkflowInfoViewModel
    {
        public long Id { get; set; }
        public long Sequence { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime LastModifiedDateTime { get; set; }
        public string CreatorId { get; set; }
        public string ModifierUserId { get; set; }
        public string RowId { get; set; }
    }
}
