using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;
using System;

namespace MES.Domain.Commands.Workflow.WorkflowMessage
{
    public class GetWorkflowMessageSidebarCommand : Command
    {
        public long Id { get; set; }
        public string Attachment { get; set; }
        public string Title { get; set; }
        public string Note { get; set; }
        public bool IsDone { get; set; } = false;
        public WorkflowMessageType Type { get; set; }
        public long WorkflowStepId { get; set; }
        public string SenderName { get; set; }
        public string SenderAvatar { get; set; }
        public DateTime MessageTime { get; set; }
        public bool IsRead { get; set; }
        public bool IsDeleted { get; set; }
        public string RowId { get; set; }
    }
}
