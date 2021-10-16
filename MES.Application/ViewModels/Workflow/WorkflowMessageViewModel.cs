using MES.Application.Library.Enums;

namespace MES.Application.ViewModels.Workflow
{
    public class WorkflowMessageViewModel
    {
        public long Id { get; set; }
        public string Attachment { get; set; }
        public string Title { get; set; }
        public string Note { get; set; }
        public bool IsDone { get; set; } = false;
        public WorkflowMessageType Type { get; set; }
        public long? RelatedMessageId { get; set; }
        public long WorkflowStepId { get; set; }
        public string RowId { get; set; }
    }
}
