using System;

namespace MES.Application.ViewModels.WorkflowProcess
{
    public class WorkflowProcessTemplateViewModel
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime LastModifiedDateTime { get; set; }
        public string CreatorId { get; set; }
        public string ModifierUserId { get; set; }
        public string RowId { get; set; }
    }
}
