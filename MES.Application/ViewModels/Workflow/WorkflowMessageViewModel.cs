using MES.Application.Library.Enums;
using System;
using System.Collections.Generic;

namespace MES.Application.ViewModels.Workflow
{
    public class WorkflowMessageViewModel
    {
        public long Id { get; set; }
        public string Attachment { get; set; }
        public string Title { get; set; }
        public string MessageContent { get; set; }
        public bool IsDone { get; set; } = false;
        public WorkflowMessageType Type { get; set; }
        public string TreeId { get; set; }
        public long? RelatedMessageId { get; set; }
        public long WorkflowStepId { get; set; }
        public string RowId { get; set; }
    }

    public class WorkflowMessageSidebarViewModel
    {
        public long Id { get; set; }
        public long? RelatedMessageId { get; set; }
        public string Attachment { get; set; }
        public string Title { get; set; }
        public string MessageContent { get; set; }
        public bool IsDone { get; set; } = false;
        public WorkflowMessageType Type { get; set; }
        public long WorkflowStepId { get; set; }
        public string SenderName { get; set; }
        public string SenderAvatar { get; set; }
        public DateTime MessageTime { get; set; }
        public bool IsRead { get; set; }
        public bool IsDeleted { get; set; }
        public int TotalItemCount { get; set; }
        public string RowId { get; set; }
        public string Route { get; set; }
    }

    public class WorkflowMessageContentViewModel
    {
        public long Id { get; set; }
        public long WorkflowStepId { get; set; }
        public string Attachment { get; set; }
        public string Title { get; set; }
        public string Note { get; set; }
        public bool IsDone { get; set; } = false;
        public WorkflowMessageType Type { get; set; }
        public string SenderName { get; set; }
        public string SenderAvatar { get; set; }
        public string SenderId { get; set; }
        public DateTime MessageTime { get; set; }
        public string RowId { get; set; }
        public string Route { get; set; }
        public long? RelatedMessageId { get; set; }
        public List<ContentAttachment> Attachments { get; set; }
        public List<WorkflowMessageContentViewModel> RelatedMessages { get; set; } = new List<WorkflowMessageContentViewModel>();
    }

    public class ContentAttachment
    {
        public string Name { get; set; }
        public string FileName { get; set; }
        public string FileLocation { get; set; }
        public string FileSize { get; set; }
        public string FileExtension { get; set; }
        public string RowId { get; set; }
    }
}
