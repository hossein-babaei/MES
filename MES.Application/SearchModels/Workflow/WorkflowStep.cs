using MES.Application.Library.Enums;
using System;
using System.Collections.Generic;

namespace MES.Application.SearchModels.Workflow
{
    public class WorkflowStepSearchModel
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public int StepSequence { get; set; }
        public int EntrySequence { get; set; }
        public int? ReturnToStepSequence { get; set; }
        public WorkflowStepStatus Status { get; set; }
        public long WorkflowInfoId { get; set; }
        public WorkflowInfoSearchModel WorkflowInfo { get; set; }
        public long FunctionId { get; set; }
        public SystemFunctionSearchModel SystemFunction { get; set; }
        public long? RouteId { get; set; }
        public SystemRouteSearchModel SystemRoute { get; set; }
        public long? PreviousStepId { get; set; }
        public WorkflowStepSearchModel PreviousStep { get; set; }
        public DateTime CreateDateTime { get; set; } = DateTime.Now;
        public string CreatorId { get; set; }
        public ApplicationUserSearchModel Creator { get; set; }
        public string ModifierId { get; set; }
        public ApplicationUserSearchModel Modifier { get; set; }

        public ICollection<WorkflowMessageSearchModel> WorkflowMessages_WorkflowStepId { get; set; }
        public ICollection<WorkflowStepDataSearchModel> WorkflowStepDatas_WorkflowStepId { get; set; }
    }
}
