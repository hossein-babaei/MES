using MES.Application.Library.Enums;
using System;

namespace MES.Application.ViewModels.Workflow
{
    public class WorkflowStepViewModel
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public int EntrySequence { get; set; }
        public int? ReturnToStepSequence { get; set; }
        public WorkflowStepStatus Status { get; set; }
        public long WorkflowInfoId { get; set; }
        public long FunctionId { get; set; }
        public long? RouteId { get; set; }
        public long? PreviousStepId { get; set; }
        public DateTime CreateDateTime { get; set; } = DateTime.Now;
        public string CreatorId { get; set; }
        public string ModifierId { get; set; }
        public string RowId { get; set; }
    }

    public class MakeCategoryFromFunctionsViewModel
    {
        public string FunctionRowId { get; set; }
        public string FunctionName { get; set; }
    }

    //public class WorkflowStepDiagramViewModel
    //{
    //    public long Id { get; set; }
    //    public DateTime CreateDateTime { get; set; }
    //    public string StepRowId { get; set; }
    //    public string Title { get; set; }
    //    public int StepSequence { get; set; }
    //    public int? ReturnToStepSequence { get; set; }
    //    public WorkflowStepStatus Status { get; set; }
    //    public string CreatorName { get; set; }
    //    public string ModifierName { get; set; }
    //}
}
