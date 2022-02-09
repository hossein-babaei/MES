using MES.Application.Library.Enums;
using System;
using System.Collections.Generic;

namespace MES.Application.SearchModels.Workflow
{
    public class WorkflowMessageSearchModel
    {
        public long Id { get; set; }
        public DateTime CreateDateTime { get; set; } = DateTime.Now;
        public string Title { get; set; }
        public string MessageContent { get; set; }
        public string Attachment { get; set; }
        public bool IsDone { get; set; } = false;
        public WorkflowMessageType Type { get; set; }
        public string TreeId { get; set; }
        public long? RelatedMessageId { get; set; }
        public WorkflowMessageSearchModel RelatedMessage { get; set; }
        public long WorkflowStepId { get; set; }
        public WorkflowStepSearchModel WorkflowStep { get; set; }
        public ICollection<WorkflowRecipientSearchModel> Recipients { get; set; }
    }
}
