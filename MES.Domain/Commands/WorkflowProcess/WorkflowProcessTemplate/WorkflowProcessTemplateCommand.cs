using MES.Domain.Core.Commands;
using System;

namespace MES.Domain.Commands.WorkflowProcess.WorkflowProcessTemplate
{
    public class WorkflowProcessTemplateCommand : Command
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime LastModifiedDateTime { get; set; }
        public string CreatorId { get; set; }
        public string ModifierUserId { get; set; }
    }
}
