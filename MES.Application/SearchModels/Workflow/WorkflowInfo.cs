using MES.Application.SearchModels.WorkflowProcess;
using System;
using System.Collections.Generic;

namespace MES.Application.SearchModels.Workflow
{
    public class WorkflowInfoSearchModel
    {
        public long Id { get; set; }
        public DateTime CreateDateTime { get; set; } = DateTime.Now;
        public DateTime LastModifiedDateTime { get; set; } = DateTime.Now;
        public bool IsClosed { get; set; } = false;
        public long WorkflowProcessTemplateId { get; set; }
        public WorkflowProcessTemplateSearchModel WorkflowProcessTemplate { get; set; }
        public string CreatorId { get; set; }
        public ApplicationUserSearchModel Creator { get; set; }
        public string ModifierUserId { get; set; }
        public ApplicationUserSearchModel Modifier { get; set; }
        public WorkflowTempInfoSearchModel WorkflowTempInfo_WorkflowInfoId { get; set; }
        public ICollection<WorkflowStepSearchModel> WorkflowSteps_WorkflowInfoId { get; set; }
    }
}
