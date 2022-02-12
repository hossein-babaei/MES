using MES.Application.SearchModels.Workflow;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.SearchModels.WorkflowProcess
{
    public class WorkflowProcessTemplateSearchModel
    {
        [Key]
        public long Id { get; set; }
        public string Title { get; set; }
        public DateTime CreateDateTime { get; set; } = DateTime.Now;
        public DateTime LastModifiedDateTime { get; set; } = DateTime.Now;
        public string CreatorId { get; set; }
        public ApplicationUserSearchModel Creator { get; set; }
        public string ModifierUserId { get; set; }
        public ApplicationUserSearchModel Modifier { get; set; }

        public WorkflowTempInfoSearchModel WorkflowTempInfo_WorkflowProcessTemplateId { get; set; }
        public ICollection<WorkflowInfoSearchModel> Workflow_WorkFlowProcessTemplateId { get; set; }
    }
}
