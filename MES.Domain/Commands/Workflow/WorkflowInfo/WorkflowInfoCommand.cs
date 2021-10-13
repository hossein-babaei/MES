using MES.Domain.Core.Commands;
using System;

namespace MES.Domain.Commands.Workflow.WorkflowInfo
{
    public class WorkflowInfoCommand : Command
    {
        public long Id { get; set; }
        public long Sequence { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime LastModifiedDateTime { get; set; }
        public string CreatorId { get; set; }
        public string ModifierUserId { get; set; }
    }
}
